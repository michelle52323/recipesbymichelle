function normalizeQuantity(raw) {
    if (!raw) return '';

    // Collapse all whitespace to single spaces
    let cleaned = raw.replace(/\s+/g, ' ').trim();

    // Remove spaces around slashes (e.g., "1 / 2" → "1/2")
    cleaned = cleaned.replace(/\s*\/\s*/g, '/');

    // Match mixed number: "1 1/2"
    const mixedMatch = cleaned.match(/^(\d+)\s+(\d+)\/(\d+)$/);
    if (mixedMatch) {
        return `${mixedMatch[1]} ${mixedMatch[2]}/${mixedMatch[3]}`;
    }

    // Match simple fraction: "3/4"
    const fractionMatch = cleaned.match(/^(\d+)\/(\d+)$/);
    if (fractionMatch) {
        return `${fractionMatch[1]}/${fractionMatch[2]}`;
    }

    // Match whole number: "2"
    const wholeMatch = cleaned.match(/^\d+$/);
    if (wholeMatch) {
        return cleaned;
    }

    // If none match, return cleaned string for validation to catch
    return cleaned;
}

function requiresPlural(qtyString, measurementSystem) {
    if (!qtyString) return false;

    if (measurementSystem === "Imperial") {
        return requiresPluralImperial(qtyString);
    }
    else if (measurementSystem === "Metric") {
        return requiresPluralMetric(qtyString);
    }
    
}

function requiresPluralImperial(qtyString) {
    // Normalize and trim input
    const normalized = qtyString.trim();

    // Convert common fractions to decimals
    const fractionMatch = normalized.match(/^(\d+)?\s*(\d+)\/(\d+)$/); // e.g. "1 1/2" or "½"
    let value;

    if (fractionMatch) {
        const whole = parseInt(fractionMatch[1] || "0", 10);
        const numerator = parseInt(fractionMatch[2], 10);
        const denominator = parseInt(fractionMatch[3], 10);
        value = whole + numerator / denominator;
    } else {
        // Try parsing as float
        value = parseFloat(normalized);
    }

    // If it's not a number, default to plural for safety
    if (isNaN(value)) return true;

    return value > 1;
}

function requiresPluralMetric(qtyString) {
    const normalized = qtyString.trim();

    // Try parsing as float
    const value = parseFloat(normalized);

    // If it's not a number or less than or equal to 1, return false
    if (isNaN(value) || value <= 1.0) return false;

    // If greater than 1, return true (plural)
    return true;
}

function isValidUnit(input, isPlural, unitLookup) {
    if (!input || !unitLookup || unitLookup.length === 0) return null;

    const cleanedName = input.replace(/\s+/g, '');

    const exception = checkUnitExceptions(cleanedName);

    if (exception) return exception;

    // Pass 1: Full match
    const full = fullMatch(cleanedName, isPlural, unitLookup);
    if (full) return full;

    // Pass 2: First two characters match
    const partial = firstTwoMatch(cleanedName, isPlural, unitLookup);
    if (partial) return partial;

    // No match found
    return null;
}

function checkUnitExceptions(input) {
    const normalized = input.trim().toLowerCase().replace(/\./g, '').replace(/\s+/g, '');

    const exceptions = {
        'floz': 'fl oz',
        'fl.oz.': 'fl oz',
        'floz.': 'fl oz',
        'fl.oz': 'fl oz'
    };

    return exceptions[normalized] || null;
}

function fullMatch(input, isPlural, unitList) {
    if (!input || !unitList || unitList.length === 0) return null;

    const normalized = input.trim().toLowerCase();

    for (const unit of unitList) {
        // Match against Abbreviation
        if (unit.Abbreviation?.toLowerCase() === normalized) {
            return unit.Abbreviation;
        }

        // Match against Description or Plural
        if (
            unit.Description?.toLowerCase() === normalized ||
            unit.Plural?.toLowerCase() === normalized
        ) {
            return isPlural ? unit.Plural : unit.Description;
        }
    }

    // No match found
    return null;
}

function firstTwoMatch(input, isPlural, unitList) {
    if (!input || !unitList || unitList.length === 0) return null;

    const normalized = input.trim().toLowerCase();
    const prefix = normalized.slice(0, 2);

    for (const unit of unitList) {
        const descPrefix = unit.Description?.toLowerCase().slice(0, 2);
        const pluralPrefix = unit.Plural?.toLowerCase().slice(0, 2);
        const abbrevPrefix = unit.Abbreviation?.toLowerCase().slice(0, 2);

        if (prefix === descPrefix || prefix === pluralPrefix) {
            return isPlural ? unit.Plural : unit.Description;
        }
        if (prefix === abbrevPrefix)
            return unit.Abbreviation;
    }

    // No match found
    return null;
}