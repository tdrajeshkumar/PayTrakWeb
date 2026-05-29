(function () {
    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    const token = tokenInput ? tokenInput.value : '';
    const endpointBase = document.getElementById('simple-import-endpoint-base')?.value || '';
    const importType = document.getElementById('simple-import-type')?.value || '';
    const statusElement = document.getElementById('simple-import-status');
    const errorsElement = document.getElementById('simple-import-errors');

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
                RequestVerificationToken: token
            },
            body: JSON.stringify(payload)
        });

        return response.json();
    }

    async function uploadFile(sessionId, file) {
        const formData = new FormData();
        formData.append('sessionId', sessionId);
        formData.append('file', file);

        const response = await fetch(`${endpointBase}/Upload`, {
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
        const uploadButton = document.getElementById('btn-simple-import-upload');
        const fileInput = document.getElementById('simple-import-file');
        const file = fileInput?.files?.[0];
        if (!file) {
            setErrors('Choose a workbook before uploading.');
            return;
        }

        const payGroupId = document.getElementById('simple-import-paygroup')?.value || '';
        const wageDateFrom = document.getElementById('simple-import-wage-from')?.value || '';
        const wageDateTo = document.getElementById('simple-import-wage-to')?.value || '';

        try {
            if (uploadButton) {
                uploadButton.setAttribute('disabled', 'disabled');
            }

            setStatus('Creating import session...');
            const sessionResult = await postJson(`${endpointBase}/CreateSession`, {
                importType,
                payGroupId: payGroupId ? Number(payGroupId) : null,
                wageDateFrom: wageDateFrom || null,
                wageDateTo: wageDateTo || null
            });

            if (!sessionResult.success) {
                setErrors(sessionResult.message);
                setStatus('Upload did not start.');
                return;
            }

            const sessionId = sessionResult.data.sessionId;

            setStatus('Uploading workbook...');
            const uploadResult = await uploadFile(sessionId, file);
            if (!uploadResult.success) {
                setErrors(uploadResult.message);
                setStatus('Upload failed.');
                return;
            }

            setStatus('Validating workbook...');
            const validateResult = await postJson(`${endpointBase}/Validate`, sessionId);
            if (!validateResult.success) {
                setErrors(validateResult.message);
                setStatus('Validation failed.');
                return;
            }

            setStatus('Staging rows for review...');
            const stageResult = await postJson(`${endpointBase}/Stage`, sessionId);
            if (!stageResult.success) {
                setErrors(stageResult.message);
                setStatus('Staging failed.');
                return;
            }

            window.location.href = `${endpointBase}/Review/${sessionId}`;
        } catch (error) {
            setErrors('Unable to complete the paired import workflow.');
            setStatus('Upload failed.');
        } finally {
            if (uploadButton) {
                uploadButton.removeAttribute('disabled');
            }
        }
    }

    document.getElementById('btn-simple-import-upload')?.addEventListener('click', onUpload);

    document.getElementById('simple-import-paygroup')?.addEventListener('change', async function () {
        const payGroupId = this.value;
        if (!payGroupId) {
            return;
        }

        const response = await fetch(`/TransactionWorkspace/GetPayGroup?payGroupId=${encodeURIComponent(payGroupId)}`);
        const result = await response.json();
        if (!result.success) {
            return;
        }

        const descriptionInput = document.getElementById('simple-import-paygroup-description');
        const fromInput = document.getElementById('simple-import-wage-from');
        const toInput = document.getElementById('simple-import-wage-to');
        if (descriptionInput) {
            descriptionInput.value = result.data.name || result.data.shortName || '';
        }
        if (fromInput && result.data.wageDateFrom) {
            fromInput.value = result.data.wageDateFrom.substring(0, 10);
        }
        if (toInput && result.data.wageDateTo) {
            toInput.value = result.data.wageDateTo.substring(0, 10);
        }
    });
})();
