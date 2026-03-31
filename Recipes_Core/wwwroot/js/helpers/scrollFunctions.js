function focusTargetInput(scrollContainer, quantityInput) {

    if (quantityInput && scrollContainer) {
        requestAnimationFrame(() => {
            const containerRect = scrollContainer.getBoundingClientRect();
            const inputRect = quantityInput.getBoundingClientRect();

            const relativeOffset = inputRect.top - containerRect.top + scrollContainer.scrollTop;

            scrollContainer.scrollTo({
                top: relativeOffset - 20,
                behavior: "auto"
            });

            setTimeout(() => {
                quantityInput.focus({ preventScroll: true });
            }, 10);
        });
    }

}

function focusTargetInputMobile(scrollContainer, quantityInput) {
    if (!scrollContainer || !quantityInput) return;

    const originalScrollY = window.scrollY;

    // Step 1: Observe container height changes
    const observer = new ResizeObserver(() => {
        // Step 2: Once layout stabilizes, scroll and focus
        requestAnimationFrame(() => {
            const containerRect = scrollContainer.getBoundingClientRect();
            const inputRect = quantityInput.getBoundingClientRect();

            const relativeOffset = inputRect.top - containerRect.top + scrollContainer.scrollTop;

            scrollContainer.scrollTo({
                top: relativeOffset - 20,
                behavior: "smooth"
            });

            // Step 3: Delay focus until scroll finishes
            setTimeout(() => {
                quantityInput.focus({ preventScroll: true });

                // Step 4: Restore page scroll if keyboard nudges it
                setTimeout(() => {
                    if (window.scrollY !== originalScrollY) {
                        window.scrollTo({ top: originalScrollY, behavior: "auto" });
                    }
                }, 100);
            }, 300);
        });

        // Stop observing after first layout change
        observer.disconnect();
    });

    // Start observing the scroll container
    observer.observe(scrollContainer);
}


function focusTargetInputAddRowMobile(scrollContainer, quantityInput) {
    if (!scrollContainer || !quantityInput) return;

    // Step 1: Scroll the container to the add row
    const addRow = quantityInput.closest('.grid-page-add-row');
    if (addRow) {
        const rowOffsetTop = addRow.offsetTop;
        const containerOffsetTop = scrollContainer.offsetTop;
        const scrollTop = rowOffsetTop - containerOffsetTop - 40; // Adjust for padding/header

        scrollContainer.scrollTo({
            top: scrollTop,
            behavior: 'smooth'
        });

        // Step 2: Optional highlight
        addRow.classList.add('highlight-row');
        setTimeout(() => addRow.classList.remove('highlight-row'), 1500);
    }

    // Step 3: Focus input if visible
    const isVisible = quantityInput.offsetParent !== null;
    if (isVisible) {
        quantityInput.focus();
    }
}

function scrollInnerContainerToReveal(contentElement) {
    const scrollContainer = document.querySelector(".grid-overflow-box"); // Adjust selector as needed
    if (!scrollContainer || !contentElement) return;

    const containerRect = scrollContainer.getBoundingClientRect();
    const contentRect = contentElement.getBoundingClientRect();

    const offsetTop = contentRect.top - containerRect.top;
    const offsetBottom = contentRect.bottom - containerRect.bottom;

    // If bottom of content is below visible area, scroll down
    if (offsetBottom > 0) {
        scrollContainer.scrollTop += offsetBottom + 16; // Add padding
    }

    // If top of content is above visible area, scroll up
    if (offsetTop < 0) {
        scrollContainer.scrollTop += offsetTop - 16; // Add padding
    }
}