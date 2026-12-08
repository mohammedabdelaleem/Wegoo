
// ========================================
// WEGOO IMAGE FILTER
// ========================================

window.WegooImageFilter = (function () {

    const allowedImageFormats = [
        ".jpg",
        ".jpeg",
        ".png",
        ".avif",
        ".heic"
    ];

    const maxSize = 3 * 1024 * 1024; // 3 MB

    // DOM Elements
    const uploadInput = document.getElementById("statusUpload");
    const imagePreview = document.getElementById("img-preview");
    const imageActions = document.getElementById("image-actions");
    const removeImageBtn = document.getElementById("remove-image-btn");
    const imageError = document.getElementById("image-error");
    const removeImageInput = document.getElementById("RemoveImage");

    // State
    let existingImageUrl = null;
    let selectedFile = null;


    // ========================================
    // VALIDATION
    // ========================================

    function validateImage(file) {

        if (!file) return true;

        const extension = file.name
            .substring(file.name.lastIndexOf("."))
            .toLowerCase();

        if (!allowedImageFormats.includes(extension)) {
            showImageError(
                "Invalid image format. Allowed: JPG, JPEG, PNG, AVIF, HEIC."
            );

            return false;
        }

        if (file.size > maxSize) {
            showImageError(
                "Image size must not exceed 3 MB."
            );

            return false;
        }

        return true;
    }


    // ========================================
    // IMAGE PREVIEW
    // ========================================

    function previewImage(file) {

        const reader = new FileReader();

        reader.onload = function (e) {

            imagePreview.onload = function () {
                imagePreview.classList.remove("d-none");
                imageActions.classList.remove("d-none");
            };

            imagePreview.onerror = function () {
                // Some browsers cannot preview HEIC or AVIF.
                imagePreview.src = "";
                imagePreview.classList.add("d-none");

                imageActions.classList.remove("d-none");

                showImageError(
                    "Image selected successfully, but your browser cannot preview this format."
                );
            };

            imagePreview.src = e.target.result;
        };

        reader.readAsDataURL(file);
    }


    // ========================================
    // FILE SELECTION
    // ========================================

    function handleImageSelection() {

        clearImageError();

        const file = uploadInput.files[0];

        if (!file) return;

        if (!validateImage(file)) {
            uploadInput.value = "";
            selectedFile = null;
            return;
        }

        selectedFile = file;

        // A new image replaces the previous one.
        removeImageInput.value = "false";

        previewImage(file);
    }


    // ========================================
    // REMOVE IMAGE
    // ========================================

    function removeSelectedImage() {

        // Case 1: User selected a new image.
        // Restore the original image if editing.

        if (selectedFile) {

            selectedFile = null;
            uploadInput.value = "";

            if (existingImageUrl) {
                imagePreview.src = existingImageUrl;
                imagePreview.classList.remove("d-none");
                imageActions.classList.remove("d-none");

                removeImageInput.value = "false";
            }
            else {
                hidePreview();
                removeImageInput.value = "false";
            }

            clearImageError();
            return;
        }

        // Case 2: User wants to remove the existing image.

        if (existingImageUrl) {
            removeImageInput.value = "true";
            existingImageUrl = null;
        }

        uploadInput.value = "";

        hidePreview();
        clearImageError();
    }


    // ========================================
    // EXISTING IMAGE (EDIT MODE)
    // ========================================

    function setExistingImage(imageUrl) {

        selectedFile = null;
        existingImageUrl = imageUrl;

        uploadInput.value = "";

        removeImageInput.value = "false";

        if (imageUrl) {
            imagePreview.src = imageUrl;
            imagePreview.classList.remove("d-none");
            imageActions.classList.remove("d-none");
        }
        else {
            hidePreview();
        }

        clearImageError();
    }


    // ========================================
    // RESET
    // ========================================

    function reset() {

        selectedFile = null;
        existingImageUrl = null;

        uploadInput.value = "";

        removeImageInput.value = "false";

        hidePreview();
        clearImageError();
    }


    function hidePreview() {

        imagePreview.onload = null;
        imagePreview.onerror = null;

        imagePreview.src = "";
        imagePreview.classList.add("d-none");

        imageActions.classList.add("d-none");
    }


    // ========================================
    // ERROR HANDLING
    // ========================================

    function showImageError(message) {

        imageError.textContent = message;
        imageError.classList.remove("d-none");
    }


    function clearImageError() {

        imageError.textContent = "";
        imageError.classList.add("d-none");
    }


    // ========================================
    // INITIALIZATION
    // ========================================

    function init() {

        uploadInput.addEventListener(
            "change",
            handleImageSelection
        );

        removeImageBtn.addEventListener(
            "click",
            removeSelectedImage
        );
    }


    // Public API
    return {
        init,
        validateImage,
        setExistingImage,
        reset,
        clearImageError
    };

})();


// Initialize
document.addEventListener("DOMContentLoaded", function () {
    WegooImageFilter.init();
});
