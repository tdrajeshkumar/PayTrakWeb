window.PayTrakEmployeeSearch = (function () {
    function init(root) {
        const drawer = root || document.querySelector("[data-employee-search-drawer='true']");
        if (!drawer) {
            return null;
        }

        const selectors = {
            backdrop: drawer.getAttribute("data-backdrop"),
            toggleButton: drawer.getAttribute("data-toggle-button"),
            searchInput: drawer.getAttribute("data-search-input"),
            tableBody: drawer.getAttribute("data-table-body"),
            selectedCodesInput: drawer.getAttribute("data-selected-codes-input"),
            loadUrl: drawer.getAttribute("data-load-url") || "",
            collapseFullSelectionToAll: drawer.getAttribute("data-collapse-full-selection-to-all") === "true"
        };

        const backdrop = selectors.backdrop ? document.querySelector(selectors.backdrop) : null;
        const toggleButton = selectors.toggleButton ? document.querySelector(selectors.toggleButton) : null;
        const searchInput = selectors.searchInput ? document.querySelector(selectors.searchInput) : null;
        const tableBody = selectors.tableBody ? document.querySelector(selectors.tableBody) : null;
        const selectedCodesInput = selectors.selectedCodesInput ? document.querySelector(selectors.selectedCodesInput) : null;
        const totalCount = drawer.querySelector("[data-employee-total]");
        const selectedCount = drawer.querySelector("[data-employee-selected]");
        const filterRow = drawer.querySelector("[data-employee-filter-row]");
        const filterControls = filterRow ? Array.from(filterRow.querySelectorAll("select, input")) : [];
        const selectionModeName = drawer.getAttribute("data-selection-mode-name") || "selectionMode";
        const modeRadios = Array.from(drawer.querySelectorAll("input[name='" + cssEscape(selectionModeName) + "']"));

        function open() {
            drawer.classList.add("is-open");
            drawer.setAttribute("aria-hidden", "false");
            if (backdrop) {
                backdrop.hidden = false;
            }
            if (toggleButton) {
                toggleButton.setAttribute("aria-expanded", "true");
            }
        }

        function close() {
            drawer.classList.remove("is-open");
            drawer.setAttribute("aria-hidden", "true");
            if (backdrop) {
                backdrop.hidden = true;
            }
            if (toggleButton) {
                toggleButton.setAttribute("aria-expanded", "false");
            }
        }

        function toggle() {
            if (drawer.classList.contains("is-open")) {
                close();
                return;
            }

            open();
        }

        function rows() {
            return tableBody ? Array.from(tableBody.querySelectorAll("tr[data-employee-code]")) : [];
        }

        function checkedRows() {
            return rows().filter(function (row) {
                const checkbox = row.querySelector(".employee-search-check");
                return checkbox && checkbox.checked;
            });
        }

        function selectedCodes() {
            return checkedRows().map(function (row) {
                return (row.getAttribute("data-employee-code") || "").trim();
            }).filter(Boolean);
        }

        function selectedCodesFromInput() {
            return ((selectedCodesInput && selectedCodesInput.value) || "")
                .split(",")
                .map(function (item) { return item.trim(); })
                .filter(Boolean);
        }

        function selectedMode() {
            return (modeRadios.find(function (radio) { return radio.checked; }) || {}).value || "all";
        }

        function setSelectedMode(mode) {
            modeRadios.forEach(function (item) {
                item.checked = item.value === mode;
            });
        }

        function syncSelectedCodes() {
            const codes = selectedCodes();
            const currentMode = selectedMode();
            const total = rows().length;
            const isFullSelection = selectors.collapseFullSelectionToAll && total > 0 && codes.length === total;

            if (currentMode !== "filter") {
                if (isFullSelection) {
                    setSelectedMode("all");
                } else if (codes.length > 0) {
                    setSelectedMode("selection");
                } else {
                    setSelectedMode("all");
                }
            }

            if (selectedCodesInput) {
                selectedCodesInput.value = selectedMode() === "selection" ? codes.join(",") : "";
            }
            drawer.dispatchEvent(new CustomEvent("employee-search:selected", {
                bubbles: true,
                detail: {
                    selectedCodes: codes,
                    scopeMode: selectedMode(),
                    total: total,
                    selected: selectedMode() === "all" && selectors.collapseFullSelectionToAll ? total : codes.length
                }
            }));
        }

        function syncCounts() {
            const total = rows().length;
            const checked = selectedCodes().length;
            const mode = selectedMode();
            const selected = mode === "all" && selectors.collapseFullSelectionToAll ? total : checked;
            if (totalCount) {
                totalCount.textContent = total.toString();
            }
            if (selectedCount) {
                selectedCount.textContent = selected.toString();
            }
            drawer.dispatchEvent(new CustomEvent("employee-search:counts", {
                bubbles: true,
                detail: {
                    total: total,
                    selected: selected
                }
            }));
        }

        function syncSelectionMode() {
            const mode = selectedMode();
            const isFilter = mode === "filter";
            filterControls.forEach(function (control) {
                control.disabled = !isFilter;
            });
            if (filterRow) {
                filterRow.classList.toggle("is-disabled", !isFilter);
            }
            if (selectedCodesInput && mode !== "selection") {
                selectedCodesInput.value = "";
            }
        }

        function syncRowSelectionState() {
            rows().forEach(function (row) {
                const checkbox = row.querySelector(".employee-search-check");
                row.classList.toggle("is-selected", !!checkbox && checkbox.checked);
            });
        }

        function filterRows() {
            const text = ((searchInput && searchInput.value) || "").trim().toLowerCase();
            rows().forEach(function (row) {
                const code = (row.getAttribute("data-employee-code") || "").toLowerCase();
                const name = (row.getAttribute("data-employee-name") || "").toLowerCase();
                const visible = !text || code.indexOf(text) >= 0 || name.indexOf(text) >= 0;
                row.classList.toggle("is-hidden", !visible);
            });
        }

        function renderEmployees(employees) {
            if (!tableBody) {
                return;
            }

            const selectedSet = new Set(selectedCodesFromInput().map(function (item) {
                return item.toUpperCase();
            }));

            if (!employees || employees.length === 0) {
                tableBody.innerHTML = '<tr class="employee-search-empty-row"><td colspan="3">No employees were found for the selected criteria.</td></tr>';
                if (searchInput) {
                    searchInput.disabled = true;
                    searchInput.value = "";
                }
                syncSelectedCodes();
                syncRowSelectionState();
                syncCounts();
                return;
            }

            tableBody.innerHTML = employees.map(function (employee) {
                const code = employee.employeeCode || "";
                const name = employee.employeeName || "";
                const checked = selectedSet.has(code.toUpperCase()) ? " checked" : "";
                return '<tr data-employee-code="' + escapeAttribute(code) + '" data-employee-name="' + escapeAttribute(name) + '">' +
                    '<td class="employee-search-check-col">' +
                    '<input type="checkbox" class="form-check-input employee-search-check" data-employee-code="' + escapeAttribute(code) + '"' + checked + ' />' +
                    '</td>' +
                    '<td>' + escapeHtml(code) + '</td>' +
                    '<td>' + escapeHtml(name) + '</td>' +
                    '</tr>';
            }).join("");

            if (searchInput) {
                searchInput.disabled = false;
            }
            filterRows();
            syncSelectedCodes();
            syncRowSelectionState();
            syncCounts();
        }

        function loadEmployees() {
            if (!selectors.loadUrl) {
                return;
            }

            const form = drawer.closest("form");
            if (!form) {
                return;
            }

            const button = drawer.querySelector("[data-employee-load]");
            const originalText = button ? button.textContent : "";
            const formData = new FormData(form);
            const token = form.querySelector('input[name="__RequestVerificationToken"]');

            if (button) {
                button.disabled = true;
                button.textContent = "Loading...";
            }

            fetch(selectors.loadUrl, {
                method: "POST",
                body: formData,
                headers: {
                    "Accept": "application/json",
                    "RequestVerificationToken": token ? token.value : "",
                    "X-Requested-With": "XMLHttpRequest"
                }
            })
                .then(function (response) {
                    return response.json().then(function (payload) {
                        if (!response.ok || !payload || payload.success === false) {
                            throw new Error(payload && payload.message ? payload.message : "Unable to load employees.");
                        }

                        return payload;
                    });
                })
                .then(function (payload) {
                    renderEmployees(payload.employees || []);
                    if (window.PayTrakCommon && window.PayTrakCommon.hideMessages) {
                        window.PayTrakCommon.hideMessages();
                    }
                })
                .catch(function (error) {
                    if (window.PayTrakCommon && window.PayTrakCommon.showMessage) {
                        window.PayTrakCommon.showMessage(error.message || "Unable to load employees.", false);
                    }
                })
                .finally(function () {
                    if (button) {
                        button.disabled = false;
                        button.textContent = originalText || "Load Employees";
                    }
                });
        }

        function selectAllVisible() {
            const visibleRows = rows().filter(function (row) {
                return !row.classList.contains("is-hidden");
            });
            const shouldSelect = visibleRows.some(function (row) {
                const checkbox = row.querySelector(".employee-search-check");
                return checkbox && !checkbox.checked;
            });

            visibleRows.forEach(function (row) {
                const checkbox = row.querySelector(".employee-search-check");
                if (checkbox) {
                    checkbox.checked = shouldSelect;
                }
            });

            syncSelectedCodes();
            syncRowSelectionState();
            syncCounts();
        }

        function clearSelection() {
            rows().forEach(function (row) {
                const checkbox = row.querySelector(".employee-search-check");
                if (checkbox) {
                    checkbox.checked = false;
                }
            });
            syncSelectedCodes();
            syncRowSelectionState();
            syncCounts();
        }

        if (toggleButton) {
            toggleButton.addEventListener("click", toggle);
        }
        if (backdrop) {
            backdrop.addEventListener("click", close);
        }

        drawer.querySelectorAll("[data-employee-close]").forEach(function (button) {
            button.addEventListener("click", close);
        });
        drawer.querySelectorAll("[data-employee-select-all]").forEach(function (button) {
            button.addEventListener("click", selectAllVisible);
        });
        drawer.querySelectorAll("[data-employee-clear]").forEach(function (button) {
            button.addEventListener("click", clearSelection);
        });
        drawer.querySelectorAll("[data-employee-load]").forEach(function (button) {
            button.addEventListener("click", loadEmployees);
        });

        if (searchInput) {
            searchInput.addEventListener("input", filterRows);
            searchInput.addEventListener("keydown", function (event) {
                if (event.key === "Escape") {
                    if (searchInput.value) {
                        searchInput.value = "";
                        filterRows();
                        event.preventDefault();
                        event.stopPropagation();
                        return;
                    }

                    close();
                }
            });
        }

        if (tableBody) {
            tableBody.addEventListener("change", function (event) {
                if (!event.target.classList.contains("employee-search-check")) {
                    return;
                }

                syncSelectedCodes();
                syncRowSelectionState();
                syncCounts();
            });
        }

        modeRadios.forEach(function (radio) {
            radio.addEventListener("change", function () {
                syncSelectionMode();
                syncSelectedCodes();
            });
        });

        document.addEventListener("keydown", function (event) {
            if (event.key === "Escape" && drawer.classList.contains("is-open") && document.activeElement !== searchInput) {
                close();
            }
        });

        syncSelectedCodes();
        syncSelectionMode();
        syncRowSelectionState();
        syncCounts();

        return {
            open: open,
            close: close,
            syncCounts: syncCounts,
            syncSelectedCodes: syncSelectedCodes
        };
    }

    function initAll() {
        return Array.from(document.querySelectorAll("[data-employee-search-drawer='true']")).map(init);
    }

    function cssEscape(value) {
        if (window.CSS && window.CSS.escape) {
            return window.CSS.escape(value);
        }

        return (value || "").replace(/'/g, "\\'");
    }

    function escapeHtml(value) {
        if (window.PayTrakCommon && window.PayTrakCommon.escapeHtml) {
            return window.PayTrakCommon.escapeHtml(value);
        }

        const div = document.createElement("div");
        div.textContent = value || "";
        return div.innerHTML;
    }

    function escapeAttribute(value) {
        return escapeHtml(value).replace(/"/g, "&quot;");
    }

    return {
        init: init,
        initAll: initAll
    };
})();

document.addEventListener("DOMContentLoaded", function () {
    window.PayTrakEmployeeSearch.initAll();
});
