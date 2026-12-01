document.addEventListener("DOMContentLoaded", function () {

    var form = document.getElementById("createAdminForm");

    if (form == null) {
        return;
    }

    var firstName = document.getElementById("FirstName");
    var middleName = document.getElementById("MiddleName");
    var lastName = document.getElementById("LastName");
    var phone = document.getElementById("PhoneNumber");
    var email = document.getElementById("Email");
    var password = document.getElementById("Password");
    var confirmPassword = document.getElementById("ConfirmPassword");

    // Display validation error
    function showError(input, message) {
        var errorSpan = document.querySelector('[data-valmsg-for="' + input.name + '"]');

        input.classList.add("is-invalid");

        if (errorSpan != null) {
            errorSpan.textContent = message;
        }
    }

    // Clear validation error
    function clearError(input) {
        var errorSpan = document.querySelector('[data-valmsg-for="' + input.name + '"]');

        input.classList.remove("is-invalid");

        if (errorSpan != null) {
            errorSpan.textContent = "";
        }
    }

    // Validate form
    form.addEventListener("submit", function (event) {

        var isValid = true;

        // Clear previous custom validation errors
        var inputs = [firstName, middleName, lastName, phone, email, password, confirmPassword];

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

        // Validate phone number
        var phonePattern = /^\+?[0-9\s\-()]{7,20}$/;

        if (phone.value.trim() === "") {
            showError(phone, "Phone number is required.");
            isValid = false;
        }
        else if (!phonePattern.test(phone.value.trim())) {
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

        // Validate password
        var passwordPattern = /^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}$/;

        if (password.value === "") {
            showError(password, "Password is required.");
            isValid = false;
        }
        else if (!passwordPattern.test(password.value)) {
            showError(password, "Password must have 8 characters, uppercase, lowercase, number, and special character.");
            isValid = false;
        }

        // Validate confirm password
        if (confirmPassword.value === "") {
            showError(confirmPassword, "Please confirm your password.");
            isValid = false;
        }
        else if (confirmPassword.value !== password.value) {
            showError(confirmPassword, "Passwords do not match.");
            isValid = false;
        }

        // Prevent submission if invalid
        if (!isValid) {
            event.preventDefault();
        }
    });

});