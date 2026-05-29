window.PayTrakUtilitiesTaxSheet = (function () {
    function init() {
        const page = document.querySelector(".tax-sheet-page");
        const form = document.getElementById("taxSheetForm") || document.querySelector(".tax-sheet-shell");
        if (!form) {
            return;
        }

        const currentEmployeeCodeInput = document.getElementById("currentEmployeeCode");
        const selectionModeInput = document.getElementById("selectionMode");
        const selectedEmployeeCodesInput = form.querySelector("input[name='selectedEmployeeCodes']");
        const employeeSelectionTotalInput = document.getElementById("employeeSelectionTotalCount");
        const employeeSelectionSelectedInput = document.getElementById("employeeSelectionSelectedCount");
        const employeeDrawer = document.getElementById("taxSheetEmployeeDrawer");
        const employeeSummaryText = document.getElementById("taxSheetEmployeeScopeText");
        const viewSelectedEmployeesButton = document.getElementById("btnViewSelectedEmployees");
        const toggleEmployeeDrawerButton = document.getElementById("btnToggleEmployeeDrawer");
        const filterKey = document.getElementById("filterKey");
        const filterValue = document.getElementById("filterValue");
        const filterWithEnabled = document.getElementById("filterWithEnabled");
        const payGroupSelect = document.getElementById("payGroupId");
        const loadEmployeesButton = employeeDrawer ? employeeDrawer.querySelector("[data-employee-load]") : null;

        function syncSelectionModeFromReportFilter() {
            if (!selectionModeInput) {
                return;
            }

            if (filterWithEnabled && filterWithEnabled.checked) {
                selectionModeInput.value = "filter";
                return;
            }

            const drawerMode = employeeDrawer
                ? employeeDrawer.querySelector("input[name='employeeSelectionMode']:checked")
                : null;
            selectionModeInput.value = drawerMode ? drawerMode.value : "all";
        }

        function syncFilterState() {
            const enabled = !!(filterWithEnabled && filterWithEnabled.checked);
            if (filterKey) {
                filterKey.disabled = !enabled;
            }
            if (filterValue) {
                filterValue.disabled = !enabled;
            }
        }

        function updateEmployeeSummary(detail) {
            if (!employeeSummaryText) {
                return;
            }

            const total = detail && Number.isFinite(detail.total) ? detail.total : readEmployeeTotal();
            const selected = detail && Number.isFinite(detail.selected) ? detail.selected : readEmployeeSelected();
            const mode = selectionModeInput ? selectionModeInput.value : "all";

            if (employeeSelectionTotalInput) {
                employeeSelectionTotalInput.value = total.toString();
            }

            if (employeeSelectionSelectedInput) {
                employeeSelectionSelectedInput.value = (mode === "all" || mode === "filter" ? total : selected).toString();
            }

            if (mode === "filter") {
                employeeSummaryText.textContent = "Filtered [" + total + "/" + total + "]";
                return;
            }

            if (mode === "selection") {
                employeeSummaryText.textContent = selected + "/" + total;
                return;
            }

            employeeSummaryText.textContent = "All [" + total + "/" + total + "]";
        }

        function readEmployeeTotal() {
            const count = employeeDrawer ? employeeDrawer.querySelector("[data-employee-total]") : null;
            if (count) {
                return parseInt(count.textContent || "0", 10) || 0;
            }

            return employeeSelectionTotalInput ? parseInt(employeeSelectionTotalInput.value || "0", 10) || 0 : 0;
        }

        function readEmployeeSelected() {
            const count = employeeDrawer ? employeeDrawer.querySelector("[data-employee-selected]") : null;
            if (count) {
                return parseInt(count.textContent || "0", 10) || 0;
            }

            if (selectedEmployeeCodesInput && selectedEmployeeCodesInput.value) {
                return selectedEmployeeCodesInput.value
                    .split(",")
                    .map(function (item) { return item.trim(); })
                    .filter(Boolean)
                    .length;
            }

            return employeeSelectionSelectedInput ? parseInt(employeeSelectionSelectedInput.value || "0", 10) || 0 : 0;
        }

        function syncCurrentEmployee(selectedCodes) {
            if (!currentEmployeeCodeInput) {
                return;
            }

            const codes = selectedCodes || [];
            if (codes.length === 0) {
                currentEmployeeCodeInput.value = "";
                return;
            }

            if (!currentEmployeeCodeInput.value || codes.indexOf(currentEmployeeCodeInput.value) < 0) {
                currentEmployeeCodeInput.value = codes[0];
            }
        }

        function submitWithCommand(command) {
            form.querySelectorAll('input[name="command"][data-tax-sheet-submit="true"]').forEach(function (item) {
                item.remove();
            });

            const commandInput = document.createElement("input");
            commandInput.type = "hidden";
            commandInput.name = "command";
            commandInput.value = command;
            commandInput.setAttribute("data-tax-sheet-submit", "true");
            form.appendChild(commandInput);
            form.submit();
        }

        if (filterWithEnabled) {
            filterWithEnabled.addEventListener("change", function () {
                syncFilterState();
                syncSelectionModeFromReportFilter();
                updateEmployeeSummary();
            });
        }

        if (filterKey) {
            filterKey.addEventListener("change", function () {
                if (filterWithEnabled && !filterWithEnabled.checked) {
                    return;
                }

                syncSelectionModeFromReportFilter();
                submitWithCommand("find");
            });
        }

        if (loadEmployeesButton) {
            loadEmployeesButton.addEventListener("click", function () {
                syncSelectionModeFromReportFilter();
            }, true);
        }

        if (payGroupSelect) {
            payGroupSelect.addEventListener("change", function () {
                submitWithCommand("select-paygroup");
            });
        }

        if (viewSelectedEmployeesButton && toggleEmployeeDrawerButton) {
            viewSelectedEmployeesButton.addEventListener("click", function () {
                toggleEmployeeDrawerButton.click();
            });
        }

        if (employeeDrawer) {
            employeeDrawer.addEventListener("employee-search:selected", function (event) {
                const detail = event.detail || {};
                if (selectionModeInput && !(filterWithEnabled && filterWithEnabled.checked)) {
                    selectionModeInput.value = detail.scopeMode || "all";
                }
                syncCurrentEmployee(detail.selectedCodes || []);
                updateEmployeeSummary(detail);
            });

            employeeDrawer.addEventListener("employee-search:counts", function (event) {
                updateEmployeeSummary(event.detail || {});
            });
        }

        if (form) {
            form.addEventListener("submit", function () {
                syncSelectionModeFromReportFilter();
            });
        }

        // Clicking a Tax Register row loads the employee preview via AJAX.
        const resultsGrid = document.querySelector(".tax-sheet-results-grid");
        const previewContainer = document.getElementById("taxSheetPreviewContainer");
        if (resultsGrid && currentEmployeeCodeInput && previewContainer && page) {
            resultsGrid.addEventListener("click", function (event) {
                const row = event.target.closest("[data-register-empcode]");
                if (!row) {
                    return;
                }

                const empCode = row.getAttribute("data-register-empcode") || "";
                if (!empCode) {
                    return;
                }

                resultsGrid.querySelectorAll("[data-register-empcode]").forEach(function (item) {
                    item.classList.remove("is-selected");
                });
                row.classList.add("is-selected");
                currentEmployeeCodeInput.value = empCode;

                const payGroupId = page.getAttribute("data-pay-group-id") || "0";
                const wageMonth = page.getAttribute("data-wage-month") || "0";
                const wageYear = page.getAttribute("data-wage-year") || "0";
                const url = "/Utilities/TaxSheet/Preview?payGroupId=" + encodeURIComponent(payGroupId) +
                    "&wageMonth=" + encodeURIComponent(wageMonth) +
                    "&wageYear=" + encodeURIComponent(wageYear) +
                    "&currentEmployeeCode=" + encodeURIComponent(empCode);

                previewContainer.innerHTML = "<div class=\"tax-sheet-preview-loading\">Loading...</div>";
                fetch(url, { headers: { "X-Requested-With": "XMLHttpRequest" } })
                    .then(function (response) { return response.text(); })
                    .then(function (html) { previewContainer.innerHTML = html; })
                    .catch(function () {
                        previewContainer.innerHTML = "";
                        if (window.PayTrakCommon) {
                            PayTrakCommon.showMessage("Unable to load Tax Sheet preview.", false);
                        }
                    });
            });
        }

        syncFilterState();
        syncSelectionModeFromReportFilter();
        updateEmployeeSummary();
    }

    return { init: init };
})();

document.addEventListener("DOMContentLoaded", function () {
    window.PayTrakUtilitiesTaxSheet.init();
});
