

(function () {
  'use strict';

  // ── Price filter numeric validation (client-side preview) ──────────────────
  const minPriceInput = document.getElementById('minPrice');
  const maxPriceInput = document.getElementById('maxPrice');

  function validatePriceInputs() {
    if (!minPriceInput || !maxPriceInput) return;

    const min = parseFloat(minPriceInput.value);
    const max = parseFloat(maxPriceInput.value);

    // Reset custom validity
    minPriceInput.setCustomValidity('');
    maxPriceInput.setCustomValidity('');

    if (!isNaN(min) && min < 0) {
      minPriceInput.setCustomValidity('Minimum price must be 0 or greater.');
    }
    if (!isNaN(max) && max < 0) {
      maxPriceInput.setCustomValidity('Maximum price must be 0 or greater.');
    }
    if (!isNaN(min) && !isNaN(max) && min > max) {
      maxPriceInput.setCustomValidity('Maximum price must be greater than minimum.');
    }
  }

  if (minPriceInput) minPriceInput.addEventListener('input', validatePriceInputs);
  if (maxPriceInput) maxPriceInput.addEventListener('input', validatePriceInputs);

  // ── Auto-dismiss alerts after 5s ──────────────────────────────────────────
  document.querySelectorAll('.alert').forEach(function (el) {
    setTimeout(function () {
      el.style.transition = 'opacity 0.4s';
      el.style.opacity = '0';
      setTimeout(function () { el.remove(); }, 400);
    }, 5000);
  });

  // ── Cart quantity: prevent accidental zero submission ──────────────────────
  document.querySelectorAll('.qty-input').forEach(function (input) {
    input.addEventListener('change', function () {
      const val = parseInt(this.value, 10);
      if (isNaN(val) || val < 1) {
        this.value = 1;
      }
    });
  });

  

  // ── Sort select auto-submit on change ─────────────────────────────────────
  const sortSelect = document.getElementById('sortBy');
  if (sortSelect) {
    sortSelect.addEventListener('change', function () {
      this.closest('form').submit();
    });
  }

})();
