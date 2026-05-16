document.addEventListener("DOMContentLoaded", () => {
    const form = document.getElementById("loginForm");
    if (!form) {
        return;
    }

    form.addEventListener("submit", (event) => {
        const username = form.querySelector('input[name="Username"]');
        const password = form.querySelector('input[name="Password"]');

        if (!username?.value.trim() || !password?.value.trim()) {
            event.preventDefault();
        }
    });
});
