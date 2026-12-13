import "./nav.css";

function Nav({ activePage, setActivePage, user, onLogout, cartCount = 0 }) {
  let displayName = "";
  if (user) {
    if (user.vezeteknev && user.keresztnev) {
      displayName = user.vezeteknev + " " + user.keresztnev;
    } else {
      displayName = user.email;
    }
  }

  return (
    <nav>
      <div className="nav-links-container">
        <div
          className={activePage === "home" ? "nav-links active" : "nav-links"}
          onClick={() => setActivePage("home")}
        >
          <h3>Kezdőlap</h3>
          <span className="material-symbols-outlined">home</span>
        </div>
        <div
          className={
            activePage === "planner" ? "nav-links active" : "nav-links"
          }
          onClick={() => setActivePage("planner")}
        >
          <h3>Tervező</h3>
          <span className="material-symbols-outlined">build</span>
        </div>
        <div
          className={
            activePage === "bitkovacs" ? "nav-links active" : "nav-links"
          }
          onClick={() => setActivePage("bitkovacs")}
        >
          <h3>Bit-Kovács</h3>
          <span className="material-symbols-outlined">wand_stars</span>
        </div>
        <div
          className={activePage === "parts" ? "nav-links active" : "nav-links"}
          onClick={() => setActivePage("parts")}
        >
          <h3>Alkatrészek</h3>
          <span className="material-symbols-outlined">memory</span>
        </div>
        <div
          className={
            activePage === "configurations" ? "nav-links active" : "nav-links"
          }
          onClick={() => setActivePage("configurations")}
        >
          <h3>Konfigurációk</h3>
          <span className="material-symbols-outlined">engineering</span>
        </div>
      </div>
      <div className="nav-buttons-container">
        {user ? (
          <>
            <div
              className={
                activePage === "profile" ? "nav-buttons active" : "nav-buttons"
              }
              onClick={() => setActivePage("profile")}
              title={user.email}
            >
              <h3>Fiók ({displayName})</h3>
              <span className="material-symbols-outlined">person</span>
            </div>
            <button
              type="button"
              className="nav-buttons nav-logout-btn"
              onClick={onLogout}
            >
              <h3>Kijelentkezés</h3>
            </button>
          </>
        ) : (
          <div
            className={
              activePage === "login" ? "nav-buttons active" : "nav-buttons"
            }
            onClick={() => setActivePage("login")}
          >
            <h3>Bejelentkezés</h3>
            <span className="material-symbols-outlined">person</span>
          </div>
        )}
        <div
          className={
            activePage === "cart" ? "nav-buttons active" : "nav-buttons"
          }
          onClick={() => setActivePage("cart")}
        >
          <h3>Kosár ({cartCount})</h3>
          <span className="material-symbols-outlined">shopping_cart</span>
        </div>
      </div>
    </nav>
  );
}

export default Nav;
