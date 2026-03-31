class LayoutDetector {
    static isTouchScreen() {
        return 'ontouchstart' in window || navigator.maxTouchPoints > 0;
    }

    static isPortrait() {
        return window.innerWidth < window.innerHeight;
    }

    static isNarrow() {
        return window.innerWidth < 981;
    }

    static detectLayout() {
        const isTouch = LayoutDetector.isTouchScreen();
        const isPortrait = LayoutDetector.isPortrait();
        const isNarrow = LayoutDetector.isNarrow();

        return (isTouch && (isPortrait || isNarrow)) ? 'mobile' : 'desktop';
    }

    static setCookieIfUnset() {
        if (!document.cookie.includes('preferredLayout')) {
            const layout = LayoutDetector.detectLayout();
            //document.getElementById("preferredLayoutInput").value = layout;
            //document.getElementById("page-form").submit();

            const thirtyDaysFromNow = new Date(Date.now() + 30 * 24 * 60 * 60 * 1000).toUTCString();
            document.cookie = `preferredLayout=${layout}; path=/; expires=${thirtyDaysFromNow}`;
        }
        //const width = window.innerWidth;
        //document.cookie = `windowWidth=${width}; path=/; SameSite=Lax`;
    }
}

//document.addEventListener("DOMContentLoaded", function () {
//    //const layout = window.innerWidth <= 768 ? "mobile" : "desktop";
//    const layout = LayoutDetector.detectLayout();
//    document.getElementById("preferredLayoutInput").value = layout;
//    document.getElementById("page-form").submit();
//});

window.addEventListener('load', () => {
    LayoutDetector.setCookieIfUnset();
    //const params = new URLSearchParams(window.location.search);
    //const returnUrl = params.get("returnUrl") || "/";
    //window.location.href = returnUrl;
});