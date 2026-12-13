import { useEffect, useState } from "react";
import "./cart.css";

const API_URL = "https://localhost:7023/api";

function Cart({
  cart = [],
  user,
  token,
  onUpdateQuantity,
  onRemoveFromCart,
  onClearCart,
  onLogout,
  setActivePage,
}) {
  const [fizetesiMod, setFizetesiMod] = useState("Bankkártya");
  const [szallitasiMod, setSzallitasiMod] = useState("Futárszolgálat");
  const [addresses, setAddresses] = useState([]);
  const [selectedAddressId, setSelectedAddressId] = useState("");
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState("");
  const [sessionExpiredError, setSessionExpiredError] = useState(false);
  const [orderModal, setOrderModal] = useState(null);

  useEffect(() => {
    if (!token || !user) {
      return;
    }

    async function loadAddresses() {
      try {
        const res = await fetch(API_URL + "/Cim", {
          headers: {
            Authorization: "Bearer " + token,
          },
        });
        if (res.ok) {
          const data = await res.json();
          const sajatCimek = [];
          for (const c of data) {
            if (c.felhId === user.id) {
              sajatCimek.push(c);
            }
          }
          setAddresses(sajatCimek);
          if (sajatCimek.length > 0) {
            setSelectedAddressId(String(sajatCimek[0].id));
          } else {
            setSelectedAddressId("");
          }
        }
      } catch (err) {
        console.error("Hiba történt:", err);
      }
    }

    loadAddresses();
  }, [token, user]);

  let nettoOsszeg = 0;
  let bruttoOsszeg = 0;
  for (const item of cart) {
    const egysegBrutto = Math.round(item.nettoAr * (1 + item.afa / 100));
    nettoOsszeg += item.nettoAr * item.mennyiseg;
    bruttoOsszeg += egysegBrutto * item.mennyiseg;
  }

  async function handlePlaceOrder() {
    setError("");
    setSessionExpiredError(false);

    if (!user || !token) {
      setError("A rendelés leadásához előbb be kell jelentkezned!");
      return;
    }

    if (cart.length === 0) {
      setError("A kosarad üres.");
      return;
    }

    setSubmitting(true);
    try {
      const orderPayload = {
        felhasznaloId: user.id,
        kuponId: null,
        szalCimId: selectedAddressId ? Number(selectedAddressId) : null,
        szamCimId: selectedAddressId ? Number(selectedAddressId) : null,
        statusz: "Leadva",
        bruttoOsszeg: bruttoOsszeg,
        nettoOsszeg: nettoOsszeg,
        rendelesDatum: new Date().toISOString(),
        fizetesiMod: fizetesiMod,
        szallitasiMod: szallitasiMod,
      };

      const orderRes = await fetch(API_URL + "/Rendeles", {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
          Authorization: "Bearer " + token,
        },
        body: JSON.stringify(orderPayload),
      });

      if (!orderRes.ok) {
        if (orderRes.status === 401) {
          setSessionExpiredError(true);
          setError("A munkamenet lejárt, kérlek jelentkezz be újra!");
        } else {
          const msg = await orderRes.text();
          setError(
            msg ||
              "Nem sikerült létrehozni a rendelést (hibakód: " +
                orderRes.status +
                ")."
          );
        }
        return;
      }

      const createdOrder = await orderRes.json();

      for (const item of cart) {
        const itemRes = await fetch(API_URL + "/RendAlkMegrendel", {
          method: "POST",
          headers: {
            "Content-Type": "application/json",
            Authorization: "Bearer " + token,
          },
          body: JSON.stringify({
            rendId: createdOrder.id,
            alkId: item.id,
            mennyiseg: item.mennyiseg,
            nettoAr: item.nettoAr,
            afa: item.afa,
          }),
        });

        if (!itemRes.ok) {
          const itemErr = await itemRes.text();
          setError(
            itemErr ||
              "A rendelés létrejött (#" +
                createdOrder.id +
                "), de egy tétel mentése sikertelen volt."
          );
          return;
        }
      }

      const itemCount = cart.length;
      setOrderModal({ order: createdOrder, itemCount: itemCount });
      onClearCart();
    } catch (err) {
      console.error("Hiba történt:", err);
      setError("Szerver hiba. Kérlek próbáld meg később!");
    } finally {
      setSubmitting(false);
    }
  }

  async function handleRelogin() {
    if (onLogout) {
      await onLogout();
    }
    setActivePage("login");
  }

  function handleCloseModal() {
    setOrderModal(null);
    setActivePage("home");
  }

  return (
    <section className="cartPage">
      <div className="cartContainer">
        <h2>Kosár</h2>

        {error && (
          <div className="cartError">
            <span>{error}</span>
            {sessionExpiredError && (
              <button
                type="button"
                className="cartPrimaryBtn"
                onClick={handleRelogin}
              >
                Bejelentkezés újra
              </button>
            )}
          </div>
        )}

        {cart.length === 0 ? (
          <div className="cartEmpty">
            <p>A kosarad jelenleg üres.</p>
            <button
              type="button"
              className="cartPrimaryBtn"
              onClick={() => setActivePage("parts")}
            >
              Alkatrészek megtekintése
            </button>
          </div>
        ) : (
          <>
            <div className="cartItemsList">
              {cart.map((item) => {
                const unitBrutto = Math.round(
                  item.nettoAr * (1 + item.afa / 100)
                );
                const rowBrutto = unitBrutto * item.mennyiseg;

                return (
                  <div key={item.id} className="cartItemRow">
                    <div className="cartItemInfo">
                      <h3>{item.nev}</h3>
                      <p>
                        Egységár: {unitBrutto.toLocaleString("hu-HU")} Ft (Nettó:{" "}
                        {item.nettoAr.toLocaleString("hu-HU")} Ft)
                      </p>
                    </div>

                    <div className="cartItemControls">
                      <button
                        type="button"
                        className="cartQtyBtn"
                        onClick={() => onUpdateQuantity(item.id, -1)}
                      >
                        -
                      </button>
                      <span className="cartQtyValue">{item.mennyiseg} db</span>
                      <button
                        type="button"
                        className="cartQtyBtn"
                        onClick={() => onUpdateQuantity(item.id, 1)}
                      >
                        +
                      </button>
                    </div>

                    <div className="cartItemSubtotal">
                      {rowBrutto.toLocaleString("hu-HU")} Ft
                    </div>

                    <button
                      type="button"
                      className="cartRemoveBtn"
                      onClick={() => onRemoveFromCart(item.id)}
                    >
                      Eltávolítás
                    </button>
                  </div>
                );
              })}
            </div>

            <div className="cartOptionsGrid">
              <div className="cartField">
                <label htmlFor="cart-payment">Fizetési mód</label>
                <select
                  id="cart-payment"
                  value={fizetesiMod}
                  onChange={(e) => setFizetesiMod(e.target.value)}
                >
                  <option value="Bankkártya">Bankkártya</option>
                  <option value="Utánvét">Utánvét</option>
                  <option value="Banki átutalás">Banki átutalás</option>
                </select>
              </div>

              <div className="cartField">
                <label htmlFor="cart-shipping">Szállítási mód</label>
                <select
                  id="cart-shipping"
                  value={szallitasiMod}
                  onChange={(e) => setSzallitasiMod(e.target.value)}
                >
                  <option value="Futárszolgálat">Futárszolgálat</option>
                  <option value="Csomagpont">Csomagpont</option>
                  <option value="Személyes átvétel">Személyes átvétel</option>
                </select>
              </div>

              {user && token && addresses.length > 0 && (
                <div className="cartField">
                  <label htmlFor="cart-address">Mentett cím</label>
                  <select
                    id="cart-address"
                    value={selectedAddressId}
                    onChange={(e) => setSelectedAddressId(e.target.value)}
                  >
                    <option value="">Nincs kiválasztott cím</option>
                    {addresses.map((addr) => (
                      <option key={addr.id} value={String(addr.id)}>
                        {addr.iranyitoszam} {addr.telepules},{" "}
                        {addr.kozteruletNev} {addr.kozteruletTipus}{" "}
                        {addr.hazszam}
                      </option>
                    ))}
                  </select>
                </div>
              )}
            </div>

            <div className="cartSummary">
              <div>
                <p>
                  Nettó összesen:{" "}
                  <strong>{nettoOsszeg.toLocaleString("hu-HU")} Ft</strong>
                </p>
                <p className="cartTotalBrutto">
                  Bruttó végösszeg:{" "}
                  <strong>{bruttoOsszeg.toLocaleString("hu-HU")} Ft</strong>
                </p>
              </div>

              <div className="cartSummaryActions">
                <button
                  type="button"
                  className="cartSecondaryBtn"
                  onClick={() => setActivePage("parts")}
                >
                  Vásárlás folytatása
                </button>
                <button
                  type="button"
                  className="cartPrimaryBtn"
                  disabled={submitting || !user || !token || cart.length === 0}
                  onClick={handlePlaceOrder}
                >
                  {submitting ? "Rendelés küldése..." : "Rendelés leadása"}
                </button>
              </div>
            </div>

            {(!user || !token) && (
              <div className="cartAuthNotice">
                <span>
                  A rendelés leadásához kérlek jelentkezz be a fiókodba.
                </span>
                <button
                  type="button"
                  className="cartPrimaryBtn"
                  onClick={() => setActivePage("login")}
                >
                  Bejelentkezés
                </button>
              </div>
            )}
          </>
        )}
      </div>

      {orderModal && (
        <div className="cartModalOverlay">
          <div className="cartModalBox">
            <h3>Sikeres rendelés!</h3>
            <p className="cartModalSubtitle">
              A szerver rögzítette a rendelésedet.
            </p>
            <div className="cartModalDetails">
              <p>
                <strong>Rendelés azonosító:</strong> #{orderModal.order.id}
              </p>
              <p>
                <strong>Státusz:</strong> {orderModal.order.statusz}
              </p>
              <p>
                <strong>Rögzített tételek száma:</strong>{" "}
                {orderModal.itemCount} féle termék
              </p>
              <p>
                <strong>Nettó összeg:</strong>{" "}
                {Number(orderModal.order.nettoOsszeg).toLocaleString("hu-HU")}{" "}
                Ft
              </p>
              <p>
                <strong>Bruttó összeg:</strong>{" "}
                {Number(orderModal.order.bruttoOsszeg).toLocaleString("hu-HU")}{" "}
                Ft
              </p>
              <p>
                <strong>Fizetési mód:</strong>{" "}
                {orderModal.order.fizetesiMod || fizetesiMod}
              </p>
              <p>
                <strong>Szállítási mód:</strong>{" "}
                {orderModal.order.szallitasiMod || szallitasiMod}
              </p>
            </div>
            <button
              type="button"
              className="cartPrimaryBtn"
              onClick={handleCloseModal}
            >
              Rendben – Vissza a kezdőlapra
            </button>
          </div>
        </div>
      )}
    </section>
  );
}

export default Cart;
