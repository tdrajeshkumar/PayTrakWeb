document.addEventListener("DOMContentLoaded", () => {
    const shell = document.querySelector(".app-shell");
    const sidebarToggle = document.querySelector(".sidebar-toggle");
    const dropdownButtons = document.querySelectorAll(".sidebar-group .sidebar-link");

    if (sidebarToggle && shell) {
        sidebarToggle.addEventListener("click", () => {
            if (window.innerWidth > 991) {
                shell.classList.toggle("sidebar-collapsed");
                sidebarToggle.setAttribute("aria-expanded", (!shell.classList.contains("sidebar-collapsed")).toString());
                return;
            }

            shell.classList.toggle("sidebar-open");
            sidebarToggle.setAttribute("aria-expanded", shell.classList.contains("sidebar-open").toString());
        });
    }

    dropdownButtons.forEach((button) => {
        button.addEventListener("click", () => {
            const parent = button.closest(".sidebar-group");
            parent?.classList.toggle("is-open");
        });
    });
});
