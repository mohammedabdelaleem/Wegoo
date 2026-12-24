/////////////////////////////////////////////
//  FAVOURITES PAGE
//  The requests themselves live in PostActions.js (.fav-btn, .post-clickable) and
//  deleteItem.js. This file only keeps the saved cards in sync with their results.
/////////////////////////////////////////////
$(function () {

    const cards = () => $("#favourites-container .fav-card");
    const cardOf = (postId) => $(`#favourite-${postId}`);

    // removed cards are hidden, not destroyed: saving the post again from the modal brings them back
    function refreshPage() {
        const count = cards().not(".is-removed").length;

        $("#favourites-count").text(`${count} saved`).toggleClass("d-none", count === 0);
        $("#favourites-empty").toggleClass("d-none", count !== 0);
    }

    function removeCard(postId) {
        const card = cardOf(postId);
        if (!card.length || card.hasClass("is-removed")) return;

        card.addClass("is-removed").fadeOut(200, refreshPage);
    }

    function restoreCard(postId) {
        const card = cardOf(postId);
        if (!card.hasClass("is-removed")) return;

        card.removeClass("is-removed").stop(true, true).fadeIn(200);
        refreshPage();
    }

    // button -> the icon PostActions.js listens to (the icon ignores the pointer in css)
    $(document).on("click", ".fav-card-remove", function (e) {
        if ($(e.target).is(".fav-btn")) return; // the forwarded click bubbling back up

        $(this).prop("disabled", true).attr("aria-busy", "true")
            .find(".fav-btn").trigger("click");
    });

    const postIdFrom = (settings, key) => new URLSearchParams(settings.data).get(key);

    $(document).on("ajaxSuccess", function (e, xhr, settings, res) {

        if (settings.url === "/Post/TogglePostFavourite") {
            const postId = postIdFrom(settings, "PostId");

            if (res.isFavourite) {
                restoreCard(postId);
            } else {
                removeCard(postId);
                toastr.success("Removed from favourites");
            }
        }

        // the owner deleted the post from the details modal
        if (settings.url === "/Post/RemoveHidePost" && res.action === "deleted")
            removeCard(postIdFrom(settings, "id"));
    });

    $(document).on("ajaxError", function (e, xhr, settings) {
        if (settings.url === "/Post/TogglePostFavourite")
            toastr.error("Could not update your favourites. Please try again.");
    });

    $(document).on("ajaxComplete", function (e, xhr, settings) {
        if (settings.url === "/Post/TogglePostFavourite")
            cardOf(postIdFrom(settings, "PostId")).find(".fav-card-remove")
                .prop("disabled", false).removeAttr("aria-busy");
    });
});
