window.PayTrakUtilitiesTaxSheet = (function () {
    function init() {
        const employeeSearch = document.getElementById("employeeSearch");
        const employeeList = document.getElementById("employeeList");
        const currentEmployeeCodeInput = document.getElementById("currentEmployeeCode");
        const selectedEmployeeCodesInput = document.getElementById("selectedEmployeeCodes");
        const selectionModeInput = document.getElementById("selectionMode");
        const page = document.querySelector(".tax-sheet-page");
        const filterKey = document.getElementById("filterKey");
        const filterValue = document.getElementById("filterValue");
        const filterWithEnabled = document.getElementById("filterWithEnabled");
        const drawer = document.getElementById("taxSheetEmployeeDrawer");
        const backdrop = document.getElementById("taxSheetEmployeeDrawerBackdrop");
        const toggleButton = document.getElementById("btnToggleEmployeeDrawer");
        const selectedCount = document.getElementById("taxSheetSelectedCount");
        const selectAllEmployees = document.getElementById("selectAllEmployees");
        const form = document.querySelector(".tax-sheet-shell");
        const loadEmployeesButton = document.getElementById("btnLoadEmployees");
        const applySelectionButton = document.getElementById("btnApplyEmployeeSelection");
        const clearSelectionButton = document.getElementById("btnClearEmployeeSelection");
        const hideButtons = [document.getElementById("btnHideEmployeeDrawer"), document.getElementById("btnHideEmployeeDrawerSecondary")];

        if (employeeSearch && employeeList) {
            employeeSearch.addEventListener("input", function () {
                const term = employeeSearch.value.trim().toLowerCase();
                employeeList.querySelectorAll("[data-employee-code]").forEach(function (row) {
                    const code = (row.getAttribute("data-employee-code") || "").toLowerCase();
                    const name = (row.getAttribute("data-employee-name") || "").toLowerCase();
                    row.hidden = term.length > 0 && code.indexOf(term) === -1 && name.indexOf(term) === -1;
                });
                syncSelectAllState();
            });
        }

        if (employeeList && currentEmployeeCodeInput && selectedEmployeeCodesInput) {
            employeeList.addEventListener("change", function (event) {
                const checkbox = event.target.closest(".tax-sheet-employee-check");
                if (!checkbox) {
                    return;
                }

                const row = checkbox.closest("[data-employee-code]");
                if (checkbox.checked && row) {
                    currentEmployeeCodeInput.value = row.getAttribute("data-employee-code") || "";
                } else if (!checkbox.checked && currentEmployeeCodeInput.value === checkbox.value) {
                    const firstChecked = employeeList.querySelector(".tax-sheet-employee-check:checked");
                    currentEmployeeCodeInput.value = firstChecked ? firstChecked.value : "";
                }

                syncSelectionUi();
            });

            employeeList.addEventListener("click", function (event) {
                const row = event.target.closest("[data-employee-code]");
                if (!row || event.target.closest("input")) {
                    return;
                }

                const checkbox = row.querySelector(".tax-sheet-employee-check");
                if (!checkbox) {
                    return;
                }

                checkbox.checked = !checkbox.checked;
                checkbox.dispatchEvent(new Event("change", { bubbles: true }));
            });
        }

        if (selectAllEmployees && employeeList) {
            selectAllEmployees.addEventListener("change", function () {
                getVisibleEmployeeRows().forEach(function (row) {
                    const checkbox = row.querySelector(".tax-sheet-employee-check");
                    if (!checkbox) {
                        return;
                    }

                    checkbox.checked = selectAllEmployees.checked;
                });

                const firstChecked = employeeList.querySelector(".tax-sheet-employee-check:checked");
                if (currentEmployeeCodeInput) {
                    currentEmployeeCodeInput.value = firstChecked ? firstChecked.value : "";
                }

                syncSelectionUi();
            });
        }

        if (filterWithEnabled && filterKey && filterValue) {
            filterWithEnabled.addEventListener("change", function () {
                syncFilterState();
                syncSelectionMode();
            });

            syncFilterState();
        }

        if (toggleButton && drawer && backdrop) {
            toggleButton.addEventListener("click", function () {
                drawer.classList.add("is-open");
                drawer.setAttribute("aria-hidden", "false");
                backdrop.hidden = false;
                toggleButton.setAttribute("aria-expanded", "true");
            });

            backdrop.addEventListener("click", closeDrawer);
            hideButtons.forEach(function (button) {
                if (button) {
                    button.addEventListener("click", closeDrawer);
                }
            });

            document.addEventListener("keydown", function (event) {
                if (event.key === "Escape" && drawer.classList.contains("is-open")) {
                    closeDrawer();
                }
            });
        }

        if (loadEmployeesButton && form) {
            loadEmployeesButton.addEventListener("click", function () {
                if (selectionModeInput) {
                    selectionModeInput.value = filterWithEnabled && filterWithEnabled.checked
                        ? "filter"
                        : "all";
                }
                submitWithCommand("load-employees");
            });
        }

        if (applySelectionButton) {
            applySelectionButton.addEventListener("click", function () {
                syncSelectionUi();
                syncSelectionMode();
                closeDrawer();
            });
        }

        if (clearSelectionButton && employeeList) {
            clearSelectionButton.addEventListener("click", function () {
                employeeList.querySelectorAll(".tax-sheet-employee-check").forEach(function (checkbox) {
                    checkbox.checked = false;
                });
                currentEmployeeCodeInput.value = "";
                syncSelectionUi();
                syncSelectionMode();
            });
        }

        const payGroupSelect = document.getElementById("payGroupId");
        if (payGroupSelect && form) {
            payGroupSelect.addEventListener("change", function () {
                submitWithCommand("select-paygroup");
            });
        }

        // Clicking a Tax Register row loads the employee preview via AJAX (no full page reload).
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
                resultsGrid.querySelectorAll("[data-register-empcode]").forEach(function (r) {
                    r.classList.remove("is-selected");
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

                previewContainer.innerHTML = "<div class=\"tax-sheet-preview-loading\">Loading\u2026</div>";
                fetch(url, { headers: { "X-Requested-With": "XMLHttpRequest" } })
                    .then(function (response) { return response.text(); })
                    .then(function (html) { previewContainer.innerHTML = html; })
                    .catch(function () {
                        previewContainer.innerHTML = '';
                        if (window.PayTrakCommon) { PayTrakCommon.showMessage('Unable to load Tax Sheet preview.', false); }
                    });
            });
        }

        if (filterKey && form) {
            filterKey.addEventListener("change", function () {
                if (filterWithEnabled && !filterWithEnabled.checked) {
                    return;
                }
                syncSelectionMode();
                submitWithCommand("find");
            });
        }

        if (selectedEmployeeCodesInput) {
            syncSelectionUi();
        }

        if (form) {
            form.addEventListener("submit", function () {
                syncSelectionMode();
            });
        }

        const lastCommand = page ? (page.getAttribute("data-last-command") || "").toLowerCase() : "";
        if (lastCommand === "load-employees" && drawer && backdrop && toggleButton) {
            drawer.classList.add("is-open");
            drawer.setAttribute("aria-hidden", "false");
            backdrop.hidden = false;
            toggleButton.setAttribute("aria-expanded", "true");
        }

        function syncSelectionUi() {
            const checked = employeeList
                ? Array.from(employeeList.querySelectorAll(".tax-sheet-employee-check:checked"))
                : [];
            const employeeCodes = checked.map(function (item) {
                return item.value;
            });

            if (selectedEmployeeCodesInput) {
                selectedEmployeeCodesInput.value = employeeCodes.join(",");
            }

            if (!currentEmployeeCodeInput.value && employeeCodes.length > 0) {
                currentEmployeeCodeInput.value = employeeCodes[0];
            }

            if (selectedCount) {
                selectedCount.textContent = employeeCodes.length.toString();
            }

            if (employeeList) {
                employeeList.querySelectorAll("[data-employee-code]").forEach(function (row) {
                    const code = row.getAttribute("data-employee-code") || "";
                    row.classList.toggle("is-selected", employeeCodes.indexOf(code) >= 0);
                });
            }

            syncSelectAllState();
        }

        function syncSelectionMode() {
            if (!selectionModeInput) {
                return;
            }

            if (filterWithEnabled && filterWithEnabled.checked) {
                selectionModeInput.value = "filter";
                return;
            }

            if (selectedEmployeeCodesInput && selectedEmployeeCodesInput.value.trim().length > 0) {
                selectionModeInput.value = "selection";
                return;
            }

            selectionModeInput.value = "all";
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

        function submitWithCommand(command) {
            if (!form) {
                return;
            }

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

        function closeDrawer() {
            if (!drawer || !backdrop || !toggleButton) {
                return;
            }

            drawer.classList.remove("is-open");
            drawer.setAttribute("aria-hidden", "true");
            backdrop.hidden = true;
            toggleButton.setAttribute("aria-expanded", "false");
        }

        function getVisibleEmployeeRows() {
            return employeeList
                ? Array.from(employeeList.querySelectorAll("[data-employee-code]")).filter(function (row) {
                    return !row.hidden;
                })
                : [];
        }

        function syncSelectAllState() {
            if (!selectAllEmployees) {
                return;
            }

            const visibleRows = getVisibleEmployeeRows();
            const visibleCheckboxes = visibleRows
                .map(function (row) { return row.querySelector(".tax-sheet-employee-check"); })
                .filter(function (checkbox) { return !!checkbox; });

            if (visibleCheckboxes.length === 0) {
                selectAllEmployees.checked = false;
                selectAllEmployees.indeterminate = false;
                return;
            }

            const checkedCount = visibleCheckboxes.filter(function (checkbox) { return checkbox.checked; }).length;
            selectAllEmployees.checked = checkedCount === visibleCheckboxes.length;
            selectAllEmployees.indeterminate = checkedCount > 0 && checkedCount < visibleCheckboxes.length;
        }
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", init);
    } else {
        init();
    }

    return {
        init: init
    };
})();
