window.PayTrakUtilitiesPaySheet = (function () {
    function init() {
        const page = document.querySelector(".pay-sheet-page");
        const form = document.getElementById("paySheetForm");
        if (!form) {
            return;
        }

        const payGroup = document.getElementById("payGroupId");
        const payGroupDescription = document.getElementById("payGroupDescription");
        const reportType = document.getElementById("reportKey");
        const ptLocation = document.getElementById("ptLocation");
        const filterKey = document.getElementById("filterKey");
        const filterValue = document.getElementById("filterValue");
        const selectionRadios = Array.from(form.querySelectorAll("input[name='selectionMode']"));
        const employeeDrawer = document.getElementById("paySheetEmployeeDrawer");
        const employeeSummary = document.getElementById("paySheetSelectedEmployeeSummary");
        const employeeViewButton = document.getElementById("btnViewEmployeeSelection");
        const employeeToggleButton = document.getElementById("btnToggleEmployeeDrawer");

        function selectedMode() {
            return (selectionRadios.find(function (radio) { return radio.checked; }) || {}).value || "all";
        }

        function syncPayGroupDescription() {
            if (!payGroup || !payGroupDescription) {
                return;
            }

            const selected = payGroup.selectedOptions.length ? payGroup.selectedOptions[0] : null;
            payGroupDescription.value = selected ? selected.getAttribute("data-description") || "" : "";
        }

        function syncReportFilter() {
            const isFilterMode = selectedMode() === "filter";
            [filterKey, filterValue].forEach(function (control) {
                if (control) {
                    control.disabled = !isFilterMode;
                }
            });
        }

        function syncReport() {
            if (ptLocation) {
                ptLocation.disabled = false;
            }
        }

        function updateEmployeeSummary(detail) {
            if (!employeeSummary) {
                return;
            }

            const total = detail && Number.isFinite(detail.total) ? detail.total : readEmployeeTotal();
            const selected = detail && Number.isFinite(detail.selected) ? detail.selected : readEmployeeSelected();
            const mode = selectedMode();
            const isAll = mode === "all" || (total > 0 && selected === total);

            employeeSummary.textContent = isAll
                ? "All [" + total + "/" + total + "]"
                : selected + "/" + total;
        }

        function readEmployeeTotal() {
            if (!employeeDrawer) {
                return 0;
            }

            const value = employeeDrawer.querySelector("[data-employee-total]");
            return value ? parseInt(value.textContent || "0", 10) || 0 : 0;
        }

        function readEmployeeSelected() {
            if (!employeeDrawer) {
                return 0;
            }

            const value = employeeDrawer.querySelector("[data-employee-selected]");
            return value ? parseInt(value.textContent || "0", 10) || 0 : 0;
        }

        function setFilterLoading(isLoading) {
            if (!filterValue) {
                return;
            }

            filterValue.disabled = isLoading || selectedMode() !== "filter";
            if (isLoading) {
                filterValue.innerHTML = '<option value="">Loading...</option>';
            }
        }

        function loadFilterValues() {
            if (!filterKey || !filterValue) {
                return;
            }

            const key = (filterKey.value || "").trim();
            if (!key) {
                filterValue.innerHTML = '<option value=""></option>';
                syncReportFilter();
                return;
            }

            const filterRadio = form.querySelector("input[name='selectionMode'][value='filter']");
            if (filterRadio) {
                filterRadio.checked = true;
            }

            syncReportFilter();
            setFilterLoading(true);

            fetch("/Utilities/PaySheet/FilterValues?filterKey=" + encodeURIComponent(key), {
                headers: {
                    "Accept": "application/json"
                }
            })
                .then(function (response) {
                    if (!response.ok) {
                        throw new Error("Unable to load filter values.");
                    }

                    return response.json();
                })
                .then(function (payload) {
                    if (!payload || payload.success === false) {
                        throw new Error(payload && payload.message ? payload.message : "Unable to load filter values.");
                    }

                    const values = payload.values || [];
                    const options = ['<option value=""></option>'].concat(values.map(function (item) {
                        return '<option value="' + escapeHtml(item.value || "") + '">' + escapeHtml(item.label || item.value || "") + '</option>';
                    }));
                    filterValue.innerHTML = options.join("");
                })
                .catch(function (error) {
                    filterValue.innerHTML = '<option value=""></option>';
                    if (window.PayTrakCommon && window.PayTrakCommon.showMessage) {
                        window.PayTrakCommon.showMessage(error.message || "Unable to load filter values.", false);
                    }
                })
                .finally(function () {
                    syncReportFilter();
                });
        }

        function bindEvents() {
            if (payGroup) {
                payGroup.addEventListener("change", syncPayGroupDescription);
            }

            selectionRadios.forEach(function (radio) {
                radio.addEventListener("change", function () {
                    syncReportFilter();
                });
            });

            if (filterKey) {
                filterKey.addEventListener("change", loadFilterValues);
            }

            if (reportType) {
                reportType.addEventListener("change", syncReport);
            }

            if (employeeViewButton && employeeToggleButton) {
                employeeViewButton.addEventListener("click", function () {
                    employeeToggleButton.click();
                });
            }

            if (employeeDrawer) {
                employeeDrawer.addEventListener("employee-search:counts", function (event) {
                    updateEmployeeSummary(event.detail || {});
                });
                employeeDrawer.addEventListener("employee-search:selected", function () {
                    updateEmployeeSummary();
                });
            }
        }

        function openDrawerAfterEmployeeLoad() {
            const lastCommand = ((page && page.getAttribute("data-last-command")) || "").toLowerCase();
            if (lastCommand !== "employee-list") {
                return;
            }

            const toggle = document.getElementById("btnToggleEmployeeDrawer");
            if (toggle) {
                toggle.click();
            }
        }

        bindEvents();
        syncPayGroupDescription();
        syncReport();
        syncReportFilter();
        updateEmployeeSummary();
        openDrawerAfterEmployeeLoad();
    }

    function escapeHtml(value) {
        if (window.PayTrakCommon && window.PayTrakCommon.escapeHtml) {
            return window.PayTrakCommon.escapeHtml(value);
        }

        const div = document.createElement("div");
        div.textContent = value || "";
        return div.innerHTML;
    }

    return { init: init };
})();

document.addEventListener("DOMContentLoaded", function () {
    window.PayTrakUtilitiesPaySheet.init();
});
