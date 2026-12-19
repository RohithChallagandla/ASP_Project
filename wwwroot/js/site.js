// Rohith's Food Hub - small UI helpers
document.addEventListener('DOMContentLoaded', function () {
    // Filters on the menu page submit as soon as a dropdown changes
    document.querySelectorAll('select.auto-submit').forEach(function (el) {
        el.addEventListener('change', function () { el.form.submit(); });
    });

    // Success messages fade away after a few seconds
    document.querySelectorAll('.alert.auto-dismiss').forEach(function (el) {
        setTimeout(function () {
            if (window.bootstrap) { bootstrap.Alert.getOrCreateInstance(el).close(); }
        }, 4000);
    });
});

// If a food photo fails to load (offline, link removed), show the placeholder instead
document.addEventListener('error', function (e) {
    var t = e.target;
    if (t && t.tagName === 'IMG' && !t.dataset.fallback) {
        t.dataset.fallback = '1';
        t.src = '/images/placeholder.svg';
    }
}, true);
