/* ==========================================================================
   LIGHT — main.js
   CPIS-358 Internet Applications & Web Programming — Assignment 1
   External JavaScript file shared by every page.
   Sections:
     01. Helpers
     02. Sticky header + back-to-top
     03. Mobile navigation
     04. Cart counter (localStorage)
     05. Scroll reveal animation
     06. Product catalog: filter, search, sort
     07. Form validation (login, signup, contact)
     08. Password helpers (show/hide + strength)
     09. Newsletter
   ========================================================================== */
(function () {
  "use strict";

  /* 01. Helpers ------------------------------------------------------------ */
  var $ = function (selector, root) { return (root || document).querySelector(selector); };
  var $$ = function (selector, root) {
    return Array.prototype.slice.call((root || document).querySelectorAll(selector));
  };

  // Flag that JS is available so progressive-enhancement styles can kick in
  document.documentElement.classList.add("js-enabled");

  /* 02. Sticky header + back-to-top ---------------------------------------- */
  var header = $("#siteHeader");
  var backTop = $("#backTop");

  function onScroll() {
    var y = window.pageYOffset || document.documentElement.scrollTop;
    if (header) header.classList.toggle("is-scrolled", y > 8);
    if (backTop) backTop.classList.toggle("is-visible", y > 600);
  }

  window.addEventListener("scroll", onScroll, { passive: true });
  onScroll();

  if (backTop) {
    backTop.addEventListener("click", function () {
      window.scrollTo({ top: 0, behavior: "smooth" });
    });
  }

  /* 03. Mobile navigation -------------------------------------------------- */
  var navToggle = $("#navToggle");
  var nav = $("#primaryNav");

  if (navToggle && nav) {
    navToggle.addEventListener("click", function () {
      var open = nav.classList.toggle("is-open");
      navToggle.setAttribute("aria-expanded", String(open));
    });

    // Close the menu when a real link is tapped
    nav.addEventListener("click", function (event) {
      var link = event.target.closest("a");
      if (link && link.getAttribute("href") !== "#") {
        nav.classList.remove("is-open");
        navToggle.setAttribute("aria-expanded", "false");
      }
    });

    // Escape closes the menu
    document.addEventListener("keydown", function (event) {
      if (event.key === "Escape" && nav.classList.contains("is-open")) {
        nav.classList.remove("is-open");
        navToggle.setAttribute("aria-expanded", "false");
        navToggle.focus();
      }
    });
  }

  /* 04. Cart drawer + counter ---------------------------------------------- */
  var CART_KEY = "light.cart.v2";

  var cartDrawer = $("#cartDrawer");
  var cartOverlay = $("#cartOverlay");
  var cartList = $("#cartList");
  var cartEmpty = $("#cartEmpty");
  var cartSubtotal = $("#cartSubtotal");
  var cartButton = $("#cartBtn");
  var cartClose = $("#cartClose");
  var cartCheckout = $("#cartCheckout");
  var cartContinue = $("#cartContinue");

  function readCart() {
    try {
      var raw = JSON.parse(window.localStorage.getItem(CART_KEY));
      return raw && typeof raw === "object" ? raw : {};
    } catch (error) {
      return {};
    }
  }

  function writeCart(cart) {
    try {
      window.localStorage.setItem(CART_KEY, JSON.stringify(cart));
    } catch (error) {
      /* storage can be blocked in private mode — the UI still works */
    }
  }

  function money(value) {
    return Number(value).toLocaleString("en-US") + " SAR";
  }

  function cartCount(cart) {
    return Object.keys(cart).reduce(function (total, key) { return total + cart[key].qty; }, 0);
  }

  function cartTotal(cart) {
    return Object.keys(cart).reduce(function (total, key) {
      return total + cart[key].price * cart[key].qty;
    }, 0);
  }

  function paintCart() {
    var total = cartCount(readCart());
    $$(".cart-count").forEach(function (node) { node.textContent = total; });
  }

  function renderCart() {
    if (!cartList) return;

    var cart = readCart();
    var names = Object.keys(cart);

    cartList.innerHTML = "";

    if (cartEmpty) cartEmpty.hidden = names.length > 0;

    names.forEach(function (name) {
      var item = cart[name];

      var row = document.createElement("li");
      row.className = "cart-item";
      row.setAttribute("data-name", name);

      var img = document.createElement("img");
      img.src = item.img || "assets/img/banner.png";
      img.alt = "";

      var info = document.createElement("div");
      info.className = "cart-item-info";

      var title = document.createElement("p");
      title.className = "cart-item-name";
      title.textContent = name;

      var unit = document.createElement("p");
      unit.className = "cart-item-price";
      unit.textContent = money(item.price) + " each";

      var qty = document.createElement("div");
      qty.className = "qty";

      var minus = document.createElement("button");
      minus.type = "button";
      minus.setAttribute("data-step", "-1");
      minus.setAttribute("aria-label", "Decrease quantity of " + name);
      minus.textContent = "−";

      var value = document.createElement("span");
      value.textContent = item.qty;

      var plus = document.createElement("button");
      plus.type = "button";
      plus.setAttribute("data-step", "1");
      plus.setAttribute("aria-label", "Increase quantity of " + name);
      plus.textContent = "+";

      qty.appendChild(minus);
      qty.appendChild(value);
      qty.appendChild(plus);

      info.appendChild(title);
      info.appendChild(unit);
      info.appendChild(qty);

      var side = document.createElement("div");
      side.className = "cart-item-side";

      var lineTotal = document.createElement("strong");
      lineTotal.textContent = money(item.price * item.qty);

      var remove = document.createElement("button");
      remove.type = "button";
      remove.className = "cart-remove";
      remove.setAttribute("data-remove", "");
      remove.setAttribute("aria-label", "Remove " + name + " from cart");
      remove.textContent = "Remove";

      side.appendChild(lineTotal);
      side.appendChild(remove);

      row.appendChild(img);
      row.appendChild(info);
      row.appendChild(side);
      cartList.appendChild(row);
    });

    if (cartSubtotal) cartSubtotal.textContent = money(cartTotal(cart));
  }

  function openCart() {
    if (!cartDrawer) return;
    renderCart();
    cartDrawer.classList.add("is-open");
    cartDrawer.setAttribute("aria-hidden", "false");
    if (cartOverlay) cartOverlay.classList.add("is-open");
    document.body.classList.add("no-scroll");
    if (cartClose) cartClose.focus();
  }

  function closeCart() {
    if (!cartDrawer) return;
    cartDrawer.classList.remove("is-open");
    cartDrawer.setAttribute("aria-hidden", "true");
    if (cartOverlay) cartOverlay.classList.remove("is-open");
    document.body.classList.remove("no-scroll");
    if (cartButton) cartButton.focus();
  }

  if (cartButton) cartButton.addEventListener("click", openCart);
  if (cartOverlay) cartOverlay.addEventListener("click", closeCart);
  if (cartClose) cartClose.addEventListener("click", closeCart);
  if (cartContinue) cartContinue.addEventListener("click", closeCart);

  if (cartCheckout) {
    cartCheckout.addEventListener("click", function () {
      if (cartCount(readCart()) === 0) {
        showToast("Your cart is empty");
        return;
      }
      showToast("Demo store — checkout is not connected yet");
    });
  }

  document.addEventListener("keydown", function (event) {
    if (event.key === "Escape" && cartDrawer && cartDrawer.classList.contains("is-open")) {
      closeCart();
    }
  });

  if (cartList) {
    cartList.addEventListener("click", function (event) {
      var row = event.target.closest(".cart-item");
      if (!row) return;

      var name = row.getAttribute("data-name");
      var cart = readCart();
      var action = event.target;

      if (action.hasAttribute("data-remove")) {
        delete cart[name];
      } else if (action.hasAttribute("data-step") && cart[name]) {
        cart[name].qty += Number(action.getAttribute("data-step"));
        if (cart[name].qty < 1) delete cart[name];
      } else {
        return;
      }

      writeCart(cart);
      paintCart();
      renderCart();
    });
  }

  var toast = $("#toast");
  var toastText = $("#toastText");
  var toastTimer;

  function showToast(message) {
    if (!toast || !toastText) return;
    toastText.textContent = message;
    toast.classList.add("is-visible");
    window.clearTimeout(toastTimer);
    toastTimer = window.setTimeout(function () {
      toast.classList.remove("is-visible");
    }, 2600);
  }

  paintCart();
  renderCart();

  $$("[data-add-to-cart]").forEach(function (button) {
    button.addEventListener("click", function () {
      var name = button.getAttribute("data-add-to-cart");
      var card = button.closest(".product-card");
      var price = card ? Number(card.getAttribute("data-price")) : 0;
      var image = card ? card.querySelector("img") : null;

      var cart = readCart();
      if (cart[name]) {
        cart[name].qty += 1;
      } else {
        cart[name] = {
          price: price,
          img: image ? image.getAttribute("src") : "",
          qty: 1
        };
      }

      writeCart(cart);
      paintCart();
      renderCart();
      showToast(name + " added to cart");
      openCart();
    });
  });

  /* 05. Scroll reveal ------------------------------------------------------ */
  var revealItems = $$(".reveal");
  if (revealItems.length) {
    if ("IntersectionObserver" in window) {
      var observer = new IntersectionObserver(function (entries) {
        entries.forEach(function (entry) {
          if (entry.isIntersecting) {
            entry.target.classList.add("is-visible");
            observer.unobserve(entry.target);
          }
        });
      }, { threshold: 0.12 });
      revealItems.forEach(function (item) { observer.observe(item); });
    } else {
      revealItems.forEach(function (item) { item.classList.add("is-visible"); });
    }
  }

  /* 06. Product catalog ---------------------------------------------------- */
  var grid = $("#productGrid");

  if (grid) {
    var cards = $$(".product-card", grid);
    var chips = $$("[data-filter]");
    var searchInput = $("#productSearch");
    var sortSelect = $("#sortSelect");
    var resultCount = $("#resultCount");
    var emptyState = $("#emptyState");
    var activeFilter = "all";
    var query = "";

    function render() {
      var visible = 0;

      cards.forEach(function (card) {
        var matchesCategory = activeFilter === "all" || card.getAttribute("data-category") === activeFilter;
        var haystack = (card.getAttribute("data-name") + " " + card.textContent).toLowerCase();
        var matchesQuery = query === "" || haystack.indexOf(query) !== -1;
        var show = matchesCategory && matchesQuery;

        card.classList.toggle("is-hidden", !show);
        if (show) visible += 1;
      });

      // Re-order the DOM so the sort applies to visible cards too
      var mode = sortSelect ? sortSelect.value : "default";
      var ordered = cards.slice();
      if (mode === "price-asc") {
        ordered.sort(function (a, b) { return Number(a.dataset.price) - Number(b.dataset.price); });
      } else if (mode === "price-desc") {
        ordered.sort(function (a, b) { return Number(b.dataset.price) - Number(a.dataset.price); });
      } else if (mode === "name") {
        ordered.sort(function (a, b) { return a.dataset.name.localeCompare(b.dataset.name); });
      }
      ordered.forEach(function (card) { grid.appendChild(card); });

      if (resultCount) {
        resultCount.textContent = "Showing " + visible + " of " + cards.length + " products";
      }
      if (emptyState) {
        emptyState.classList.toggle("is-visible", visible === 0);
      }
    }

    chips.forEach(function (chip) {
      chip.addEventListener("click", function () {
        chips.forEach(function (other) { other.classList.remove("is-active"); });
        chip.classList.add("is-active");
        activeFilter = chip.getAttribute("data-filter");
        render();
      });
    });

    if (searchInput) {
      searchInput.addEventListener("input", function () {
        query = searchInput.value.trim().toLowerCase();
        render();
      });
    }

    if (sortSelect) sortSelect.addEventListener("change", render);

    // Deep links from the menu: products.html#consoles / #pc-hardware / #gear
    var deepLinks = { "#consoles": "console", "#pc-hardware": "pc", "#gear": "gear" };
    if (deepLinks[window.location.hash]) {
      activeFilter = deepLinks[window.location.hash];
      chips.forEach(function (chip) {
        chip.classList.toggle("is-active", chip.getAttribute("data-filter") === activeFilter);
      });
    }

    render();
  }

  /* 07. Form validation ---------------------------------------------------- */
  function rowOf(input) {
    return input.closest(".form-row");
  }

  function setValid(input, isValid) {
    var row = rowOf(input);
    if (!row) return isValid;
    row.classList.toggle("is-invalid", !isValid);
    row.classList.toggle("is-valid", isValid);
    input.setAttribute("aria-invalid", String(!isValid));
    return isValid;
  }

  function showMessage(node, text, ok) {
    if (!node) return;
    node.textContent = text;
    node.className = "form-msg " + (ok ? "is-success" : "is-error");
  }

  function isEmail(value) {
    return /^[^\s@]+@[^\s@]+\.[a-z]{2,}$/i.test(value);
  }

  function isSaudiPhone(value) {
    return /^(?:\+9665|05)\d{8}$/.test(value.replace(/[\s-]/g, ""));
  }

  // Clear the error state as soon as the shopper edits the field again
  $$(".form-row .input, .form-row .select, .form-row .textarea").forEach(function (input) {
    input.addEventListener("input", function () {
      var row = rowOf(input);
      if (row && row.classList.contains("is-invalid")) {
        row.classList.remove("is-invalid");
      }
    });
  });

  if ($("#terms")) {
    $("#terms").addEventListener("change", function () {
      if (this.checked) this.setAttribute("aria-invalid", "false");
    });
  }

  // ASP.NET mode: the form posts to the server (method="post" + antiforgery token).
  // In that case we validate in the browser first, then let the real POST continue.
  function postsToServer(form) {
    return (form.getAttribute("method") || "").toLowerCase() === "post" &&
      !!form.querySelector('input[name="__RequestVerificationToken"]');
  }

  /* Login */
  var loginForm = $("#loginForm");
  if (loginForm) {
    loginForm.addEventListener("submit", function (event) {
      var email = $("#loginEmail");
      var password = $("#loginPassword");
      var message = $("#loginMsg");

      var okEmail = setValid(email, isEmail(email.value.trim()));
      var okPassword = setValid(password, password.value.length >= 8);

      if (!okEmail || !okPassword) {
        event.preventDefault();
        showMessage(message, "Please fix the highlighted fields and try again.", false);
        return;
      }

      if (postsToServer(loginForm)) {
        return; // hand the data to ASP.NET (session + database check)
      }

      event.preventDefault();
      var name = email.value.split("@")[0];
      showMessage(message, "Welcome back, " + name + "! This is a front-end demo — no server is connected.", true);
      showToast("Logged in as " + email.value.trim());
      loginForm.reset();
    });
  }

  /* Signup */
  var signupForm = $("#signupForm");
  if (signupForm) {
    signupForm.addEventListener("submit", function (event) {
      var name = $("#fullName");
      var email = $("#signupEmail");
      var phone = $("#phone");
      var city = $("#city");
      var password = $("#signupPassword");
      var confirm = $("#confirmPassword");
      var terms = $("#terms");
      var message = $("#signupMsg");

      var checks = [
        setValid(name, name.value.trim().replace(/\s/g, "").length >= 3),
        setValid(email, isEmail(email.value.trim())),
        setValid(phone, isSaudiPhone(phone.value)),
        setValid(city, city.value !== ""),
        setValid(password, isStrongEnough(password.value)),
        setValid(confirm, confirm.value === password.value && confirm.value.length > 0)
      ];

      var termsOk = !terms || terms.checked;
      checks.push(termsOk);
      if (!termsOk) {
        terms.setAttribute("aria-invalid", "true");
      }

      if (checks.indexOf(false) !== -1) {
        event.preventDefault();
        var onlyTermsFailed = !termsOk && checks.slice(0, -1).indexOf(false) === -1;
        showMessage(
          message,
          onlyTermsFailed
            ? "Please accept the terms of service to continue."
            : "Please fix the highlighted fields and try again.",
          false
        );
        return;
      }

      if (postsToServer(signupForm)) {
        return; // hand the data to ASP.NET (INSERT into the database)
      }

      event.preventDefault();
      showMessage(message, "Account created for " + name.value.trim() + "! Check " + email.value.trim() + " to verify (demo only).", true);
      showToast("Welcome to Light, " + name.value.trim().split(" ")[0] + "!");
      signupForm.reset();
      updateStrength("");
    });
  }

  /* Contact form (About us page) */
  var contactForm = $("#contactForm");
  if (contactForm) {
    contactForm.addEventListener("submit", function (event) {
      var name = $("#contactName");
      var email = $("#contactEmail");
      var body = $("#contactMessage");
      var message = $("#contactMsg");

      var checks = [
        setValid(name, name.value.trim().length >= 3),
        setValid(email, isEmail(email.value.trim())),
        setValid(body, body.value.trim().length >= 10)
      ];

      if (checks.indexOf(false) !== -1) {
        event.preventDefault();
        showMessage(message, "Please complete the form before sending.", false);
        return;
      }

      if (postsToServer(contactForm)) {
        return; // hand the data to ASP.NET (INSERT into the Messages table)
      }

      event.preventDefault();
      showMessage(message, "Thanks " + name.value.trim().split(" ")[0] + "! Our team will reply within one business day.", true);
      showToast("Message sent");
      contactForm.reset();
    });
  }

  /* 08. Password helpers --------------------------------------------------- */
  function isStrongEnough(value) {
    return value.length >= 8 && /[a-z]/i.test(value) && /\d/.test(value);
  }

  var strengthBar = $("#strengthBar");
  var strengthLabel = $("#strengthLabel");

  function updateStrength(value) {
    if (!strengthBar || !strengthLabel) return;

    var score = 0;
    if (value.length >= 8) score += 1;
    if (/[a-z]/.test(value) && /[A-Z]/.test(value)) score += 1;
    if (/\d/.test(value)) score += 1;
    if (/[^A-Za-z0-9]/.test(value)) score += 1;

    var tones = [
      { label: "Too short", width: "8%", color: "#fb7185" },
      { label: "Weak", width: "30%", color: "#fb7185" },
      { label: "Fair", width: "55%", color: "#fbbf24" },
      { label: "Good", width: "78%", color: "#22d3ee" },
      { label: "Strong", width: "100%", color: "#34d399" }
    ];

    var tone = value.length === 0 ? tones[0] : tones[Math.max(1, score)];
    strengthBar.style.width = value.length === 0 ? "0" : tone.width;
    strengthBar.style.background = tone.color;
    strengthLabel.textContent = "Password strength: " + tone.label;
  }

  var signupPassword = $("#signupPassword");
  if (signupPassword) {
    signupPassword.addEventListener("input", function () {
      updateStrength(signupPassword.value);
    });
  }

  $$("[data-toggle-password]").forEach(function (button) {
    button.addEventListener("click", function () {
      var input = document.getElementById(button.getAttribute("data-toggle-password"));
      if (!input) return;
      var reveal = input.type === "password";
      input.type = reveal ? "text" : "password";
      button.textContent = reveal ? "Hide" : "Show";
      button.setAttribute("aria-pressed", String(reveal));
    });
  });

  /* 09. Newsletter --------------------------------------------------------- */
  var newsletterForm = $("#newsletterForm");
  if (newsletterForm) {
    newsletterForm.addEventListener("submit", function (event) {
      event.preventDefault();
      var input = $("#newsletterEmail");
      var message = $("#newsletterMsg");

      if (!isEmail(input.value.trim())) {
        input.style.borderColor = "#fb7185";
        showMessage(message, "Please enter a valid email address.", false);
        return;
      }

      input.style.borderColor = "";
      showMessage(message, "You are on the list! First drop email arrives Friday.", true);
      showToast("Subscribed to the drop list");
      newsletterForm.reset();
    });
  }

  /* 10. ASP.NET session status (runs on every page) ------------------------ */
  // /api/status is served by the ASP.NET app. When the same files are opened
  // from a plain static server the request simply fails and nothing changes.
  var headerActions = $(".header-actions");
  if (headerActions && window.fetch && /^https?:$/.test(window.location.protocol)) {
    fetch("/api/status", { headers: { Accept: "application/json" } })
      .then(function (response) { return response.ok ? response.json() : null; })
      .then(function (data) {
        if (!data) return;

        var link = document.createElement("a");
        link.className = "btn btn-ghost";
        link.href = "/account";
        link.textContent = data.loggedIn ? "Hi, " + String(data.name).split(" ")[0] : "My account";
        link.title = "Cookies + session demo page";

        var badge = document.createElement("span");
        badge.className = "session-badge" + (data.loggedIn ? " is-online" : "");
        badge.textContent = data.loggedIn ? "session active" : "guest session";
        badge.title = "Visits this session: " + data.visits + " · session id " + data.sessionId;

        headerActions.insertBefore(badge, headerActions.firstChild);
        headerActions.insertBefore(link, headerActions.firstChild);
      })
      .catch(function () {
        /* static hosting only — the ASP.NET features are simply absent */
      });
  }

  /* Keep the footer year current on every page ---------------------------- */
  $$("#year").forEach(function (node) {
    node.textContent = new Date().getFullYear();
  });
})();
