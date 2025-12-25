window.console =
  window.console ||
  (function () {
    var e = {};
    e.log =
      e.warn =
      e.debug =
      e.info =
      e.error =
      e.time =
      e.dir =
      e.profile =
      e.clear =
      e.exception =
      e.trace =
      e.assert =
        function () {};
    return e;
  })();
  $(document).ready(function () {
    var e =
      '<div class="menu-mobile-popup">' +
      '<div class="modal-menu__backdrop clear-fixed"></div> ' +
      '<div class="widget-filter">' +
      '<div class="header-ct-center menu-moblie">' +
      '<div class="sidebar-logo">' +
      '<img src="/images/logo/logomenu.png">' +
      "<h2>نوشگاه</h2>" +
      "</div> " +
      '<ul id="menu-primary-menu" class="menu">' +
      '<li class="menu-item menu-item-has-children-mobile">' +
      '<a class="item-menu">خانه</a>' +
      '<ul class="sub-menu-mobile">' +
      '<li class="menu-item-mobile current-home-1">' +
      '<a href="/">صفحه اصلی </a>' +
      "</li>" +
      "</ul>" +
      "</li>" +
      '<li class="menu-item menu-item-has-children-mobile">' +
      '<a class="item-menu">سبد خرید</a>' +
      '<ul class="sub-menu-mobile">' +
      '<li class="menu-item-mobile current-payment">' +
      '<a href="/Cart/Index">سبد خرید</a>' +
      "</li>" +
      "</ul>" +
      "</li>" +
      "</ul>" +
      "</div>" +
      "</div>" +
      "</div>";
    $("body").append(e);
  
    switchAnimate.btnmenu();
  });
  

var switchAnimate = {
  btnmenu: function () {
    $(document).on("click", ".menu-item-has-children-mobile", function () {
      var args = { duration: 600 };
      if ($(this).hasClass("active")) {
        $(this).children(".sub-menu-mobile").slideUp(args);
        $(this).removeClass("active");
      } else {
        $(".sub-menu-mobile").slideUp(args);
        $(this).children(".sub-menu-mobile").slideDown(args);
        $(".menu-item-has-children-mobile").removeClass("active");
        $(this).addClass("active");
      }
    });
  },
};
