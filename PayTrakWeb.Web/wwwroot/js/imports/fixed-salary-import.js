(function () {
    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    const token = tokenInput ? tokenInput.value : '';

    const statusElement = document.getElementById('import-status');
    const errorsElement = document.getElementById('import-errors');

    function setStatus(message) {
        if (statusElement) {
            statusElement.textContent = message;
        }
    }

    function setErrors(messages) {
        if (!errorsElement) {
            return;
        }

        errorsElement.innerHTML = Array.isArray(messages) ? messages.join('<br/>') : (messages || '');
    }

    async function postJson(url, payload) {
        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': token
            },
            body: JSON.stringify(payload)
        });

        return response.json();
    }

    async function uploadFile(sessionId, file) {
        const formData = new FormData();
        formData.append('sessionId', sessionId);
        formData.append('file', file);

        const response = await fetch('/Import/Upload', {
            method: 'POST',
            headers: {
                'RequestVerificationToken': token
            },
            body: formData
        });
        return response.json();
    }

    async function onUpload() {
        setErrors('');
        const fileInput = document.getElementById('import-file');
        if (!fileInput.files.length) {
            setErrors('Choose a workbook before uploading.');
            return;
        }

        const payGroupId = document.getElementById('import-paygroup').value;
        const wageFrom = document.getElementById('import-wage-from').value;
        const wageTo = document.getElementById('import-wage-to').value;

        setStatus('Creating import session...');
        const sessionResult = await postJson('/Import/CreateSession', {
            importType: 'FixedSalary',
            payGroupId: Number(payGroupId),
            wageDateFrom: wageFrom,
            wageDateTo: wageTo
        });
        if (!sessionResult.success) {
            setErrors(sessionResult.message);
            setStatus('Upload did not start.');
            return;
        }

        const sessionId = sessionResult.data.sessionId;

        setStatus('Uploading workbook...');
        const uploadResult = await uploadFile(sessionId, fileInput.files[0]);
        if (!uploadResult.success) {
            setErrors(uploadResult.message);
            setStatus('Upload failed.');
            return;
        }

        setStatus('Validating workbook...');
        const validateResult = await postJson('/Import/Validate', sessionId);
        if (!validateResult.success) {
            setErrors(validateResult.message);
            setStatus('Validation failed.');
            return;
        }

        setStatus('Staging rows for review...');
        const stageResult = await postJson('/Import/Stage', sessionId);
        if (!stageResult.success) {
            setErrors(stageResult.message);
            setStatus('Staging failed.');
            return;
        }

        window.location.href = `/Import/Review/${sessionId}`;
    }

    async function onCommit(event) {
        const sessionId = event.currentTarget.getAttribute('data-session-id');
        const result = await postJson('/Import/Commit', sessionId);
        const messageElement = document.getElementById('import-review-message');
        if (!result.success) {
            if (messageElement) {
                messageElement.textContent = result.message;
            }
            return;
        }

        if (messageElement) {
            messageElement.textContent = `Import committed successfully. Current state: ${result.data.workflowState}.`;
        }

        event.currentTarget.setAttribute('disabled', 'disabled');
    }

    document.getElementById('btn-upload')?.addEventListener('click', onUpload);
    document.getElementById('btn-commit-import')?.addEventListener('click', onCommit);

    document.getElementById('import-paygroup')?.addEventListener('change', async function () {
        const payGroupId = this.value;
        if (!payGroupId) {
            return;
        }

        const response = await fetch(`/TransactionWorkspace/GetPayGroup?payGroupId=${encodeURIComponent(payGroupId)}`);
        const result = await response.json();
        if (!result.success) {
            return;
        }

        document.getElementById('import-wage-from').value = result.data.wageDateFrom.substring(0, 10);
        document.getElementById('import-wage-to').value = result.data.wageDateTo.substring(0, 10);
    });
})();
