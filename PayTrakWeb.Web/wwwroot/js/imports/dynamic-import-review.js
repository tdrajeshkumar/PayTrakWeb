(function () {
    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    const token = tokenInput ? tokenInput.value : '';

    async function postJson(url, payload) {
        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                RequestVerificationToken: token
            },
            body: JSON.stringify(payload)
        });

        return response.json();
    }

    async function onCommit() {
        const sessionId = document.getElementById('dynamic-review-session-id')?.value;
        const commitUrl = document.getElementById('dynamic-review-commit-url')?.value;
        const messageElement = document.getElementById('dynamic-review-message');
        if (!sessionId || !commitUrl) {
            return;
        }

        const result = await postJson(commitUrl, sessionId);
        if (!result.success) {
            if (messageElement) {
                messageElement.textContent = result.message;
            }
            return;
        }

        if (messageElement) {
            messageElement.textContent = 'Import committed successfully.';
        }

        document.getElementById('btn-dynamic-review-commit')?.setAttribute('disabled', 'disabled');
    }

    document.getElementById('btn-dynamic-review-commit')?.addEventListener('click', onCommit);
})();
