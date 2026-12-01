
document.addEventListener("DOMContentLoaded", function () {

    var form = document.getElementById("resetAdminPasswordForm");

    if (form == null) {
        return;
    }

    var newPassword = document.getElementById("NewPassword");
    var confirmPassword = document.getElementById("ConfirmPassword");

    // Display validation error
    function showError(input, message) {
        var errorSpan = document.getElementById(input.id + "JsError");

        errorSpan.textContent = message;
        input.classList.add("is-invalid");
    }

    // Clear validation error
    function clearError(input) {
        var errorSpan = document.getElementById(input.id + "JsError");

        errorSpan.textContent = "";
        input.classList.remove("is-invalid");
    }

    // Validate password fields
    function validateForm() {
        var isValid = true;

        clearError(newPassword);
        clearError(confirmPassword);

        // Password must contain 8 characters, uppercase, lowercase,
        // number, and special character
        var passwordPattern = /^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9])(?=.*[^A-Za-z0-9]).{8,}$/;

        // Validate new password
        if (newPassword.value === "") {
            showError(newPassword, "New password is required.");
            isValid = false;
        }
        else if (!passwordPattern.test(newPassword.value)) {
            showError(newPassword, "Password must contain at least 8 characters, uppercase, lowercase, number, and special character.");
            isValid = false;
        }

        // Validate confirm password
        if (confirmPassword.value === "") {
            showError(confirmPassword, "Please confirm your password.");
            isValid = false;
        }
        else if (confirmPassword.value !== newPassword.value) {
            showError(confirmPassword, "Passwords do not match.");
            isValid = false;
        }

        return isValid;
    }

    // Validate when submitting
    form.addEventListener("submit", function (event) {
        if (!validateForm()) {
            event.preventDefault();
        }
    });

    // Clear errors when typing
    newPassword.addEventListener("input", function () {
        clearError(newPassword);
    });

    confirmPassword.addEventListener("input", function () {
        clearError(confirmPassword);
    });

});
