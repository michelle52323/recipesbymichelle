function adjustLayout() {
    const large = window.innerWidth >= 768;

    //if (large) {
    //    document.getElementById('button-grid-desktop').style.display = 'block';
    //    document.getElementById('button-grid-desktop').style.visibility = 'visible';
    //    document.getElementById('button-grid-mobile').style.display = 'none';

    //} else {
    //    document.getElementById('button-grid-desktop').style.display = 'none';
        
    //    document.getElementById('button-grid-mobile').style.display = 'block';
    //    document.getElementById('button-grid-mobile').style.visibility = 'visible';
    //}

document.getElementById('button-grid-desktop').style.display = large ? 'block' : 'none';
    document.getElementById('button-grid-mobile').style.display = large ? 'none' : 'block';
    
}

function applyLayoutStyles() {
    const large = window.innerWidth >= 768;
    const layout = getCookie('preferredLayout');
    const mobileGrid = document.getElementById('button-grid-mobile');
    const desktopGrid = document.getElementById('button-grid-desktop');
    const container = document.getElementById('button-grid-container');

    var useGrid = large ? desktopGrid : mobileGrid;

    if (layout === 'mobile') {
        useGrid.style.paddingBottom = '40px';
    }
    else { 
        useGrid.style.paddingBottom = '40px';
    }
}

//window.addEventListener('resize', adjustLayout);
//window.addEventListener('load', adjustLayout);
//window.addEventListener('resize', applyLayoutStyles);
//window.addEventListener('load', applyLayoutStyles);

