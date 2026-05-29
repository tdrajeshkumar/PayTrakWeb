(function () {
    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    const token = tokenInput ? tokenInput.value : '';

    const statusElement = document.getElementById('master-import-status');
    const errorsElement = document.getElementById('master-import-errors');

    function setStatus(message) {
        if (statusElement) {
            statusElement.textContent = message;
        }
    }

    function setErrors(message) {
        if (!errorsElement) {
            return;
        }

        errorsElement.innerHTML = Array.isArray(message) ? message.join('<br/>') : (message || '');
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

        const response = await fetch('/Imports/MasterImport/Upload', {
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
        const masterName = document.getElementById('master-import-master')?.value;
        const fileInput = document.getElementById('master-import-file');
        if (!masterName) {
            setErrors('Select a master before uploading.');
            return;
        }

        if (!fileInput || !fileInput.files.length) {
            setErrors('Choose a workbook before uploading.');
            return;
        }

        setStatus('Creating import session...');
        const sessionResult = await postJson('/Imports/MasterImport/CreateSession', { masterName });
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

        setStatus('Importing dump rows...');
        const result = await postJson('/Imports/MasterImport/ImportDump', sessionId);
        if (!result.success) {
            setErrors(result.message);
            setStatus('Import dump failed.');
            return;
        }

        window.location.href = `/Imports/MasterImport/Review/${sessionId}`;
    }

    async function onCommit(event) {
        const sessionId = event.currentTarget.getAttribute('data-session-id');
        const result = await postJson('/Imports/MasterImport/Commit', sessionId);
        const messageElement = document.getElementById('master-review-message');
        if (!result.success) {
            if (messageElement) {
                messageElement.textContent = result.message;
            }
            return;
        }

        if (messageElement) {
            messageElement.textContent = `Import Masters completed. Inserted rows: ${result.data.insertedRows}, skipped rows: ${result.data.skippedRows}.`;
        }

        event.currentTarget.setAttribute('disabled', 'disabled');
    }

    document.getElementById('btn-master-upload')?.addEventListener('click', onUpload);
    document.getElementById('btn-master-commit')?.addEventListener('click', onCommit);
})();
