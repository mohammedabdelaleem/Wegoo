
// ========================================
// WEGOO IMAGE FILTER
// Reusable for Posts and Stories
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


    // ========================================
    // SHARED VALIDATION
    // ========================================

    function validateFile(file) {

        if (!file) {
            return {
                valid: true,
                message: ""
            };
        }

        const extension = file.name
            .substring(file.name.lastIndexOf("."))
            .toLowerCase();

        if (!allowedImageFormats.includes(extension)) {
            return {
                valid: false,
                message: "Invalid image format. Allowed: JPG, JPEG, PNG, AVIF, HEIC."
            };
        }

        if (file.size > maxSize) {
            return {
                valid: false,
                message: "Image size must not exceed 3 MB."
            };
        }

        return {
            valid: true,
            message: ""
        };
    }


    // ========================================
    // CREATE IMAGE UPLOADER
    // ========================================

    function createUploader(options) {

        const uploadInput = document.getElementById(options.input);
        const imagePreview = document.getElementById(options.preview);
        const imageActions = document.getElementById(options.actions);
        const removeImageBtn = document.getElementById(options.removeButton);
        const imageError = document.getElementById(options.error);

        let selectedFile = null;
        let existingImageUrl = null;

        function notifyChange() {
            document.dispatchEvent(
                new CustomEvent("imageChanged", {
                    detail: {
                        inputId: options.input,
                        hasFile: !!selectedFile
                    }
                })
            );
        }


        // ========================================
        // ERROR HANDLING
        // ========================================

        function showError(message) {
            imageError.textContent = message;
            imageError.classList.remove("d-none");
        }

        function clearError() {
            imageError.textContent = "";
            imageError.classList.add("d-none");
        }


        // ========================================
        // PREVIEW
        // ========================================

        function previewImage(file) {

            const reader = new FileReader();

            reader.onload = function (e) {

                imagePreview.onload = function () {
                    imagePreview.classList.remove("d-none");
                    imageActions.classList.remove("d-none");
                };

                imagePreview.onerror = function () {
                    imagePreview.src = "";
                    imagePreview.classList.add("d-none");
                    imageActions.classList.remove("d-none");

                    showError(
                        "Image selected, but your browser cannot preview this format."
                    );
                };

                imagePreview.src = e.target.result;
            };

            reader.readAsDataURL(file);
        }


        // ========================================
        // VALIDATE
        // ========================================

        function validateImage(file) {

            const result = validateFile(file);

            if (!result.valid) {
                showError(result.message);
                return false;
            }

            clearError();
            return true;
        }


        // ========================================
        // FILE SELECTION
        // ========================================

        function handleImageSelection() {

            clearError();

            const file = uploadInput.files[0];

            if (!file) {
                notifyChange();
                return;
            }

            if (!validateImage(file)) {

                uploadInput.value = "";
                selectedFile = null;

                notifyChange();
                return;
            }

            selectedFile = file;

            // New image replaces existing image
            if (options.removeImageInput) {
                document.getElementById(
                    options.removeImageInput
                ).value = "false";
            }

            previewImage(file);

            notifyChange();
        }


        // ========================================
        // REMOVE IMAGE
        // ========================================

        function removeSelectedImage() {

            // Remove newly selected image
            if (selectedFile) {

                selectedFile = null;
                uploadInput.value = "";

                if (existingImageUrl) {

                    imagePreview.src = existingImageUrl;
                    imagePreview.classList.remove("d-none");
                    imageActions.classList.remove("d-none");

                } else {

                    hidePreview();
                }

                notifyChange();
                clearError();
                return;
            }

            // Remove existing image
            if (existingImageUrl) {

                existingImageUrl = null;

                if (options.removeImageInput) {
                    document.getElementById(
                        options.removeImageInput
                    ).value = "true";
                }
            }

            uploadInput.value = "";

            hidePreview();
            clearError();

            notifyChange();
        }


        // ========================================
        // EXISTING IMAGE (EDIT POST)
        // ========================================

        function setExistingImage(imageUrl) {

            selectedFile = null;
            existingImageUrl = imageUrl;

            uploadInput.value = "";

            if (options.removeImageInput) {
                document.getElementById(
                    options.removeImageInput
                ).value = "false";
            }

            if (imageUrl) {

                imagePreview.src = imageUrl;
                imagePreview.classList.remove("d-none");
                imageActions.classList.remove("d-none");

            } else {

                hidePreview();
            }

            clearError();
            notifyChange();
        }


        // ========================================
        // HIDE PREVIEW
        // ========================================

        function hidePreview() {

            imagePreview.onload = null;
            imagePreview.onerror = null;

            imagePreview.src = "";
            imagePreview.classList.add("d-none");

            imageActions.classList.add("d-none");
        }


        // ========================================
        // RESET
        // ========================================

        function reset() {

            selectedFile = null;
            existingImageUrl = null;

            uploadInput.value = "";

            if (options.removeImageInput) {
                document.getElementById(
                    options.removeImageInput
                ).value = "false";
            }

            hidePreview();
            clearError();

            notifyChange();
        }


        // ========================================
        // INITIALIZATION
        // ========================================

        uploadInput.addEventListener(
            "change",
            handleImageSelection
        );

        removeImageBtn.addEventListener(
            "click",
            removeSelectedImage
        );


        // Public API
        return {
            validateImage,
            setExistingImage,
            reset
        };
    }


    // ========================================
    // INITIALIZE BOTH UPLOADERS
    // ========================================

    let post = null;
    let story = null;

    function init() {

        if (document.getElementById("statusUpload")) {

            post = createUploader({
                input: "statusUpload",
                preview: "img-preview",
                actions: "image-actions",
                removeButton: "remove-image-btn",
                error: "image-error",
                removeImageInput: "RemoveImage"
            });
        }

        if (document.getElementById("storyUpload")) {

            story = createUploader({
                input: "storyUpload",
                preview: "story-preview",
                actions: "story-image-actions",
                removeButton: "remove-story-image",
                error: "story-image-error"
            });
        }
    }


    return {
        init,
        get post() {
            return post;
        },
        get story() {
            return story;
        }
    };

})();


document.addEventListener("DOMContentLoaded", function () {
    WegooImageFilter.init();
});
