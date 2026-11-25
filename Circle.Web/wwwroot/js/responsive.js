// =====================================================
//  Wegoo - small-screen behaviour
//  The profile dropdown in the header opens on :hover (CSS), which does not exist on touch
//  screens. On touch / narrow screens we turn the avatar into a tap-to-toggle button instead.
//  Desktop behaviour is unchanged.
// =====================================================
(function () {
    "use strict";

    var menu = document.querySelector(".profile-menu");
    if (!menu) return;

    var avatarLink = menu.querySelector(".profile-img a");
    var touchLike = window.matchMedia("(hover: none), (max-width: 991.98px)");

    function close() {
        menu.classList.remove("open");
    }

    // Tap on the avatar toggles the menu (the menu itself contains the "My Account" link)
    if (avatarLink) {
        avatarLink.addEventListener("click", function (e) {
            if (!touchLike.matches) return; // desktop: normal link to the account page
            e.preventDefault();
            menu.classList.toggle("open");
        });
    }

    // Tap anywhere else closes it
    document.addEventListener("click", function (e) {
        if (!menu.contains(e.target)) close();
    });

    // Escape key closes it (keyboard users)
    document.addEventListener("keydown", function (e) {
        if (e.key === "Escape") close();
    });

    // Rotating the phone / resizing past the breakpoint resets the state
    touchLike.addEventListener("change", close);
})();
