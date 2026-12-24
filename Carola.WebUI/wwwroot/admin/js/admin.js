function toggleSidebar() {
    const sidebar = document.getElementById('sidebar');
    const wrapper = document.getElementById('main-wrapper');
    const isMobile = window.innerWidth <= 768;
    if (isMobile) {
        sidebar.classList.toggle('mobile-open');
        document.getElementById('overlay').classList.toggle('show');
    } else {
        sidebar.classList.toggle('collapsed');
        wrapper.classList.toggle('expanded');
    }
}

function closeMobileSidebar() {
    document.getElementById('sidebar').classList.remove('mobile-open');
    document.getElementById('overlay').classList.remove('show');
}

/* ============================================================
   SUBMENU TOGGLE
============================================================ */
function toggleSubmenu(id) {
    const item = document.getElementById(id);
    item.classList.toggle('open');
}
