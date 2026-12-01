document.addEventListener("DOMContentLoaded", function () {

    var form = document.getElementById("editAdminForm");

    if (form == null) {
        return;
    }

    var firstName = document.getElementById("FirstName");
    var middleName = document.getElementById("MiddleName");
    var lastName = document.getElementById("LastName");
    var phone = document.getElementById("PhoneNumber");
    var email = document.getElementById("Email");

    // Display validation error
    function showError(input, message) {
        var errorSpan = document.getElementById(input.id + "JsError");

        if (errorSpan == null) {
            errorSpan = document.createElement("span");
            errorSpan.id = input.id + "JsError";
            errorSpan.className = "text-danger d-block";
            input.insertAdjacentElement("afterend", errorSpan);
        }

        errorSpan.textContent = message;
        input.classList.add("is-invalid");
    }

    // Clear custom validation error
    function clearError(input) {
        var errorSpan = document.getElementById(input.id + "JsError");

        if (errorSpan != null) {
            errorSpan.textContent = "";
        }

        input.classList.remove("is-invalid");
    }

    // Validate administrator
    function validateForm() {
        var isValid = true;
        var inputs = [firstName, middleName, lastName, phone, email];

        for (var i = 0; i < inputs.length; i++) {
            clearError(inputs[i]);
        }

        // Validate first name
        if (firstName.value.trim() === "") {
            showError(firstName, "First name is required.");
            isValid = false;
        }
        else if (firstName.value.trim().length < 2) {
            showError(firstName, "First name must have at least 2 characters.");
            isValid = false;
        }

        // Validate middle name (optional)
        if (middleName.value.trim() !== "" && middleName.value.trim().length < 2) {
            showError(middleName, "Middle name must have at least 2 characters.");
            isValid = false;
        }

        // Validate last name
        if (lastName.value.trim() === "") {
            showError(lastName, "Last name is required.");
            isValid = false;
        }
        else if (lastName.value.trim().length < 2) {
            showError(lastName, "Last name must have at least 2 characters.");
            isValid = false;
        }

        // Validate phone number (optional)
        var phonePattern = /^\+?[0-9\s\-()]{7,20}$/;

        if (phone.value.trim() !== "" && !phonePattern.test(phone.value.trim())) {
            showError(phone, "Enter a valid phone number.");
            isValid = false;
        }

        // Validate email
        var emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

        if (email.value.trim() === "") {
            showError(email, "Email address is required.");
            isValid = false;
        }
        else if (!emailPattern.test(email.value.trim())) {
            showError(email, "Enter a valid email address.");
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

    // Clear custom errors when the user edits a field
    var inputs = [firstName, middleName, lastName, phone, email];

    for (var i = 0; i < inputs.length; i++) {
        inputs[i].addEventListener("input", function () {
            clearError(this);
        });
    }
});