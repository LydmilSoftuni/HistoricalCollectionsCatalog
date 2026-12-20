// Български съобщения за допълнителните клиентски проверки.
if (window.jQuery && jQuery.validator) {
    jQuery.extend(jQuery.validator.messages, {
        required: "Полето е задължително.",
        number: "Въведете число.",
        digits: "Въведете само цифри.",
        maxlength: jQuery.validator.format("Въведете най-много {0} символа."),
        range: jQuery.validator.format("Въведете стойност между {0} и {1}.")
    });
}
