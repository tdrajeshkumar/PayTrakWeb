let existingSlabsTable;

document.addEventListener("DOMContentLoaded", function () {
    initializeGridEvents();
    initializeExistingSlabsTable();
    loadAllSlabs();

    document
        .getElementById("btnAddRow")
        ?.addEventListener("click", addNewRow);

    const search = document.getElementById("txtGridSearch");
    if (search) {
        search.addEventListener("keyup", function (event) {
            if (event.key === "Escape" || event.key === "Esc") {
                this.value = "";
            }

            if (existingSlabsTable) {
                existingSlabsTable.search(this.value).draw();
            }
        });
    }

    document
        .querySelector("#existingRecordsTable tbody")
        ?.addEventListener("click", function (event) {
            const row = event.target.closest("tr");
            if (!row) {
                return;
            }

            const id = row.getAttribute("data-id");
            if (!id) {
                return;
            }

            window.location.href = `/Slab/Edit/${id}`;
        });

    document.querySelector("form")
        ?.addEventListener("submit", function () {
            const saveBtn = document.querySelector("button.btn-success[type='submit']");
            if (saveBtn) {
                saveBtn.disabled = true;
                saveBtn.innerText = "Saving...";
            }
        });
});

function initializeExistingSlabsTable() {
    const table = document.getElementById("existingRecordsTable");
    if (!table) {
        return;
    }

    existingSlabsTable = PayTrakDataTable.initialize({
        tableId: "#existingRecordsTable",
        data: [],
        rowIdField: "shortName",
        columns: [],
        options: {
            paging: false,
            info: false,
            searching: true,
            ordering: true,
            dom: "t",
            scrollY: "360px",
            scrollCollapse: true
        }
    });
}

function loadAllSlabs() {
    $.get('/Slab/GetRecords')
        .done(function (response) {
            if (!response.success) {
                return;
            }

            bindExistingSlabs(response.data || []);
        });
}

function bindExistingSlabs(records) {
    existingSlabsTable = PayTrakDataTable.initialize({
        tableId: "#existingRecordsTable",
        data: records,
        rowIdField: "shortName",
        columns: [
            { data: "name", title: "Name", render: value => escapeHtml(value) },
            { data: "shortName", title: "Short Name", render: value => escapeHtml(value) },
            { data: "slabType", title: "Slab Type", render: value => escapeHtml(value) },
            { data: "month1", title: "Month 1", render: value => escapeHtml(value) },
            { data: "month2", title: "Month 2", render: value => escapeHtml(value) },
            { data: "purpose", title: "Purpose", render: value => escapeHtml(value) }
        ],
        options: {
            paging: false,
            info: false,
            searching: true,
            ordering: true,
            dom: "t",
            scrollY: "360px",
            scrollCollapse: true
        }
    });
}

function addNewRow() {
    const tbody = document.getElementById("slabDetailBody");
    const templateElement = document.getElementById("detailRowTemplate");
    if (!tbody || !templateElement) {
        return;
    }

    const template = templateElement.innerHTML;
    const index = tbody.querySelectorAll("tr.detail-row").length;
    const html = template.replaceAll("__index__", index);

    tbody.insertAdjacentHTML("beforeend", html);
    initializeGridEvents();
}

function initializeGridEvents() {
    const buttons = document.querySelectorAll(".btn-remove-row");

    buttons.forEach(btn => {
        btn.removeEventListener("click", removeRow);
        btn.addEventListener("click", removeRow);
    });
}

function removeRow() {
    const row = this.closest("tr");

    if (!row) {
        return;
    }

    const idField = row.querySelector(".detail-id");
    const deleteField = row.querySelector(".delete-flag");
    const rowId = parseInt(idField?.value || "0", 10);

    if (rowId > 0) {
        if (deleteField) {
            deleteField.value = "true";
        }

        row.style.display = "none";
        return;
    }

    row.remove();
    reIndexRows();
}

function reIndexRows() {
    const rows = document.querySelectorAll("#slabDetailBody tr.detail-row");

    rows.forEach((row, index) => {
        const elements = row.querySelectorAll("input, select");

        elements.forEach(el => {
            if (el.name) {
                el.name = el.name.replace(/SlabDetails\[\d+\]/g, `SlabDetails[${index}]`);
            }
        });
    });
}

function escapeHtml(value) {
    return $('<div/>').text(value || '').html();
}
