import { useEffect, useState } from "react";

import Header from "./components/layout/header/header.jsx";
import Nav from "./components/layout/nav/nav.jsx";
import Content from "./components/layout/content/content.jsx";
import Footer from "./components/layout/footer/footer.jsx";

import Home from "./pages/home/home.jsx";
import Planner from "./pages/planner/planner.jsx";
import Bitkovacs from "./pages/bitkovacs/bitkovacs.jsx";
import Parts from "./pages/parts/parts.jsx";
import Configurations from "./pages/configurations/configurations.jsx";
import Login from "./pages/login/login.jsx";
import Cart from "./pages/cart/cart.jsx";
import Profile from "./pages/profile/profile.jsx";

const API_URL = "https://localhost:7023/api";

const pageTitles = {
  home: "Kezdőlap",
  planner: "Konfigurátor",
  bitkovacs: "MI Konfigurátor",
  parts: "Alkatrészek",
  configurations: "Konfigurációk",
  login: "Bejelentkezés",
  profile: "Fiók",
  cart: "Kosár",
};

function App() {
  const mentettToken = localStorage.getItem("token");
  const mentettUserSzoveg = localStorage.getItem("user");
  const mentettKosarSzoveg = localStorage.getItem("cart");

  const [activePage, setActivePage] = useState("home");
  const [token, setToken] = useState(mentettToken);
  const [user, setUser] = useState(
    mentettUserSzoveg ? JSON.parse(mentettUserSzoveg) : null
  );
  const [cart, setCart] = useState(
    mentettKosarSzoveg ? JSON.parse(mentettKosarSzoveg) : []
  );
  const [products, setProducts] = useState([]);
  const [productsLoading, setProductsLoading] = useState(true);
  const [productsError, setProductsError] = useState("");

  useEffect(() => {
    async function loadProducts() {
      try {
        const response = await fetch(API_URL + "/Alkatresz");
        if (!response.ok) {
          throw new Error("HTTP hiba: " + response.status);
        }
        const data = await response.json();
        setProducts(data);
      } catch (error) {
        console.error("Hiba történt:", error);
        setProductsError("Nem sikerült betölteni a termékeket a szerverről.");
      } finally {
        setProductsLoading(false);
      }
    }

    loadProducts();
  }, []);

  function handleLoginSuccess(ujToken, ujUser) {
    localStorage.setItem("token", ujToken);
    localStorage.setItem("user", JSON.stringify(ujUser));
    setToken(ujToken);
    setUser(ujUser);
    setActivePage("home");
  }

  async function handleLogout() {
    if (token) {
      try {
        await fetch(API_URL + "/Login", {
          method: "DELETE",
          headers: {
            Authorization: "Bearer " + token,
          },
        });
      } catch (error) {
        console.error("Hiba történt:", error);
      }
    }

    localStorage.removeItem("token");
    localStorage.removeItem("user");
    setToken(null);
    setUser(null);
    setActivePage("home");
  }

  function kosarbaTesz(termek) {
    const ujKosar = [];
    let marBenneVan = false;

    for (const elem of cart) {
      if (elem.id === termek.id) {
        marBenneVan = true;
        if (termek.keszlet > 0 && elem.mennyiseg < termek.keszlet) {
          ujKosar.push({ ...elem, mennyiseg: elem.mennyiseg + 1 });
        } else {
          ujKosar.push(elem);
        }
      } else {
        ujKosar.push(elem);
      }
    }

    if (!marBenneVan) {
      ujKosar.push({ ...termek, mennyiseg: 1 });
    }

    setCart(ujKosar);
    localStorage.setItem("cart", JSON.stringify(ujKosar));
  }

  function mennyisegValtoztat(termekId, valtozas) {
    const ujKosar = [];

    for (const elem of cart) {
      if (elem.id === termekId) {
        let ujMennyiseg = elem.mennyiseg + valtozas;
        if (ujMennyiseg > 0) {
          if (elem.keszlet > 0 && ujMennyiseg > elem.keszlet) {
            ujMennyiseg = elem.keszlet;
          }
          ujKosar.push({ ...elem, mennyiseg: ujMennyiseg });
        }
      } else {
        ujKosar.push(elem);
      }
    }

    setCart(ujKosar);
    localStorage.setItem("cart", JSON.stringify(ujKosar));
  }

  function kosarbolTorol(termekId) {
    const ujKosar = cart.filter((elem) => elem.id !== termekId);
    setCart(ujKosar);
    localStorage.setItem("cart", JSON.stringify(ujKosar));
  }

  function kosarUrites() {
    setCart([]);
    localStorage.removeItem("cart");
  }

  let cartCount = 0;
  for (const elem of cart) {
    cartCount += elem.mennyiseg;
  }

  return (
    <>
      <Header pageName={pageTitles[activePage] || "Kezdőlap"} />
      <Nav
        activePage={activePage}
        setActivePage={setActivePage}
        user={user}
        onLogout={handleLogout}
        cartCount={cartCount}
      />
      <Content>
        {activePage === "home" && <Home />}
        {activePage === "planner" && <Planner />}
        {activePage === "bitkovacs" && <Bitkovacs />}
        {activePage === "parts" && (
          <Parts
            products={products}
            loading={productsLoading}
            error={productsError}
            onAddToCart={kosarbaTesz}
          />
        )}
        {activePage === "configurations" && <Configurations />}
        {activePage === "login" && (
          <Login
            onLoginSuccess={handleLoginSuccess}
            setActivePage={setActivePage}
          />
        )}
        {activePage === "profile" && (
          <Profile
            user={user}
            token={token}
            onLogout={handleLogout}
            setActivePage={setActivePage}
          />
        )}
        {activePage === "cart" && (
          <Cart
            cart={cart}
            user={user}
            token={token}
            onUpdateQuantity={mennyisegValtoztat}
            onRemoveFromCart={kosarbolTorol}
            onClearCart={kosarUrites}
            onLogout={handleLogout}
            setActivePage={setActivePage}
          />
        )}
      </Content>
      <Footer />
    </>
  );
}

export default App;
