(function () {
    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    const token = tokenInput ? tokenInput.value : '';

    const statusElement = document.getElementById('adjustment-import-status');
    const errorsElement = document.getElementById('adjustment-import-errors');
    const importTypeElement = document.getElementById('adjustment-import-type');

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

        const response = await fetch('/Imports/AdjustmentImport/Upload', {
            method: 'POST',
            headers: {
                RequestVerificationToken: token
            },
            body: formData
        });
        return response.json();
    }

    async function onUpload() {
        setErrors('');
        const fileInput = document.getElementById('adjustment-import-file');
        if (!fileInput || !fileInput.files.length) {
            setErrors('Choose a workbook before uploading.');
            return;
        }

        const payGroupId = document.getElementById('adjustment-import-paygroup')?.value;
        const wageFrom = document.getElementById('adjustment-import-wage-from')?.value;
        const wageTo = document.getElementById('adjustment-import-wage-to')?.value;
        const importType = importTypeElement ? importTypeElement.value : 'AdjustmentEarning';

        setStatus('Creating import session...');
        const sessionResult = await postJson('/Imports/AdjustmentImport/CreateSession', {
            importType,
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
        const result = await postJson('/Imports/AdjustmentImport/Validate', sessionId);
        if (!result.success) {
            setErrors(result.message);
            setStatus('Validation failed.');
            return;
        }

        window.location.href = `/Imports/AdjustmentImport/Review/${sessionId}`;
    }

    async function onCommit(event) {
        const sessionId = event.currentTarget.getAttribute('data-session-id');
        const result = await postJson('/Imports/AdjustmentImport/Commit', sessionId);
        const messageElement = document.getElementById('adjustment-review-message');
        if (!result.success) {
            if (messageElement) {
                messageElement.textContent = result.message;
            }
            return;
        }

        if (messageElement) {
            messageElement.textContent = `Adjustment import committed successfully.`;
        }

        event.currentTarget.setAttribute('disabled', 'disabled');
    }

    document.getElementById('btn-adjustment-upload')?.addEventListener('click', onUpload);
    document.getElementById('btn-adjustment-commit')?.addEventListener('click', onCommit);

    document.getElementById('adjustment-import-paygroup')?.addEventListener('change', async function () {
        const payGroupId = this.value;
        if (!payGroupId) {
            return;
        }

        const response = await fetch(`/TransactionWorkspace/GetPayGroup?payGroupId=${encodeURIComponent(payGroupId)}`);
        const result = await response.json();
        if (!result.success) {
            return;
        }

        const fromInput = document.getElementById('adjustment-import-wage-from');
        const toInput = document.getElementById('adjustment-import-wage-to');
        if (fromInput) {
            fromInput.value = result.data.wageDateFrom.substring(0, 10);
        }
        if (toInput) {
            toInput.value = result.data.wageDateTo.substring(0, 10);
        }
    });
})();
