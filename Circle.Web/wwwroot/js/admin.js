// =====================================================
//  Wegoo admin - small helpers
//  1) <form data-confirm="Are you sure?"> asks before submitting (SweetAlert2 if loaded, else confirm()).
//     Optional: data-confirm-title, data-confirm-button, data-confirm-danger="false"
//  2) Closes the phone drawer after a menu link is tapped.
//  3) <time class="js-local" datetime="...Z"> is shown in the viewer's own time zone (dates are stored in UTC).
// =====================================================
(function () {
    "use strict";

    document.addEventListener("submit", function (event) {
        var form = event.target;
        if (!(form instanceof HTMLFormElement)) return;

        var message = form.getAttribute("data-confirm");
        if (!message || form.dataset.confirmed === "true") return;

        event.preventDefault();

        var submitForm = function () {
            form.dataset.confirmed = "true";
            // requestSubmit keeps the clicked button's name/value and runs validation
            if (typeof form.requestSubmit === "function") form.requestSubmit(event.submitter || undefined);
            else form.submit();
        };

        if (window.Swal) {
            var danger = form.getAttribute("data-confirm-danger") !== "false";

            Swal.fire({
                title: form.getAttribute("data-confirm-title") || "Are you sure?",
                text: message,
                icon: danger ? "warning" : "question",
                showCancelButton: true,
                confirmButtonText: form.getAttribute("data-confirm-button") || "Yes, continue",
                cancelButtonText: "Cancel",
                confirmButtonColor: danger ? "#dc3545" : "#4f46e5",
                focusCancel: true
            }).then(function (result) {
                if (result.isConfirmed) submitForm();
            });
        } else if (window.confirm(message)) {
            submitForm();
        }
    });

    // phone drawer: close it when a link inside is tapped
    var sidebar = document.getElementById("adminSidebar");
    if (sidebar && window.bootstrap) {
        sidebar.addEventListener("click", function (event) {
            var link = event.target.closest("a.admin-nav-link");
            if (!link) return;
            var instance = window.bootstrap.Offcanvas.getInstance(sidebar);
            if (instance) instance.hide();
        });
    }

    // UTC -> local time
    document.querySelectorAll("time.js-local[datetime]").forEach(function (el) {
        var date = new Date(el.getAttribute("datetime"));
        if (isNaN(date.getTime())) return;
        el.textContent = date.toLocaleString(undefined, { dateStyle: "medium", timeStyle: "short" });
    });
})();
