import { useState } from "react";
import "./login.css";

const API_URL = "https://localhost:7023/api";

function Login({ onLoginSuccess, setActivePage }) {
  const [email, setEmail] = useState("");
  const [jelszo, setJelszo] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  async function handleSubmit(e) {
    e.preventDefault();
    setError("");

    if (email === "" || jelszo === "") {
      setError("Nem töltötted ki az adatokat!");
      return;
    }

    setLoading(true);
    try {
      const response = await fetch(API_URL + "/Login", {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify({
          email: email,
          jelszo: jelszo,
        }),
      });

      if (!response.ok) {
        if (response.status === 401) {
          setError("Hibás jelszó!");
        } else if (response.status === 404) {
          setError("Az e-mail cím nem található!");
        } else {
          setError("Sikertelen bejelentkezés (hibakód: " + response.status + ").");
        }
        return;
      }

      const token = await response.text();
      const payloadSzoveg = atob(
        token.split(".")[1].replaceAll("-", "+").replaceAll("_", "/")
      );
      const payload = JSON.parse(payloadSzoveg);
      const userId =
        payload[
          "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"
        ];

      const userRes = await fetch(API_URL + "/Felhasznalo/" + userId, {
        headers: {
          Authorization: "Bearer " + token,
        },
      });

      if (!userRes.ok) {
        setError("Nem sikerült lekérni a felhasználói adatokat.");
        return;
      }

      const userAdat = await userRes.json();
      onLoginSuccess(token, userAdat);
    } catch (err) {
      console.error("Hiba történt:", err);
      setError("Szerver hiba. Kérlek próbáld meg később!");
    } finally {
      setLoading(false);
    }
  }

  return (
    <section className="loginPage">
      <div className="loginCard">
        <h2>Bejelentkezés</h2>
        <p className="loginSubtitle">
          Lépj be a BitKovács fiókodba a rendelés leadásához.
        </p>

        {error && <div className="loginError">{error}</div>}

        <form onSubmit={handleSubmit} className="loginForm">
          <div className="loginField">
            <label htmlFor="login-email">E-mail cím</label>
            <input
              id="login-email"
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder="pelda@tesztmail.hu"
              autoComplete="email"
            />
          </div>

          <div className="loginField">
            <label htmlFor="login-password">Jelszó</label>
            <input
              id="login-password"
              type="password"
              value={jelszo}
              onChange={(e) => setJelszo(e.target.value)}
              placeholder="Add meg a jelszavad"
              autoComplete="current-password"
            />
          </div>

          <div className="loginActions">
            <button
              type="submit"
              className="loginSubmitBtn"
              disabled={loading}
            >
              {loading ? "Bejelentkezés..." : "Bejelentkezés"}
            </button>
            <button
              type="button"
              className="loginBackBtn"
              onClick={() => setActivePage("home")}
            >
              Vissza a kezdőlapra
            </button>
          </div>
        </form>
      </div>
    </section>
  );
}

export default Login;
