import { useEffect, useState } from "react";
import "./profile.css";

const API_URL = "https://localhost:7023/api";

function Profile({ user, token, onLogout, setActivePage }) {
  const [profileData, setProfileData] = useState(user);
  const [orders, setOrders] = useState([]);
  const [orderItems, setOrderItems] = useState([]);
  const [addresses, setAddresses] = useState([]);
  const [reviews, setReviews] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const [editingAddressId, setEditingAddressId] = useState(null);
  const [orszag, setOrszag] = useState("Magyarország");
  const [iranyitoszam, setIranyitoszam] = useState("");
  const [telepules, setTelepules] = useState("");
  const [kozteruletNev, setKozteruletNev] = useState("");
  const [kozteruletTipus, setKozteruletTipus] = useState("");
  const [hazszam, setHazszam] = useState("");
  const [epulet, setEpulet] = useState("");
  const [emelet, setEmelet] = useState("");
  const [ajto, setAjto] = useState("");
  const [adoszam, setAdoszam] = useState("");
  const [addressSaving, setAddressSaving] = useState(false);
  const [addressError, setAddressError] = useState("");
  const [addressSuccess, setAddressSuccess] = useState("");

  useEffect(() => {
    if (!user || !token) {
      return;
    }

    async function loadProfileData() {
      setLoading(true);
      setError("");

      try {
        const userRes = await fetch(API_URL + "/Felhasznalo/" + user.id, {
          headers: {
            Authorization: "Bearer " + token,
          },
        });
        if (userRes.ok) {
          const userAdat = await userRes.json();
          setProfileData(userAdat);
        }

        const ordersRes = await fetch(API_URL + "/Rendeles", {
          headers: {
            Authorization: "Bearer " + token,
          },
        });
        if (!ordersRes.ok) {
          setError(
            "Nem sikerült betölteni a rendeléseket (hibakód: " +
              ordersRes.status +
              ")."
          );
        } else {
          const ordersData = await ordersRes.json();
          const sajatRendelesek = [];
          for (const r of ordersData) {
            if (r.felhasznaloId === user.id && r.statusz !== "Kosár") {
              sajatRendelesek.push(r);
            }
          }
          sajatRendelesek.sort((a, b) => b.id - a.id);
          setOrders(sajatRendelesek);
        }

        const itemsRes = await fetch(API_URL + "/RendAlkMegrendel", {
          headers: {
            Authorization: "Bearer " + token,
          },
        });
        if (itemsRes.ok) {
          const itemsData = await itemsRes.json();
          setOrderItems(itemsData);
        }

        const addrRes = await fetch(API_URL + "/Cim", {
          headers: {
            Authorization: "Bearer " + token,
          },
        });
        if (addrRes.ok) {
          const addrData = await addrRes.json();
          const sajatCimek = [];
          for (const c of addrData) {
            if (c.felhId === user.id) {
              sajatCimek.push(c);
            }
          }
          setAddresses(sajatCimek);
        }

        const revRes = await fetch(API_URL + "/FelhAlkVelemenyez");
        if (revRes.ok) {
          const reviewsData = await revRes.json();
          const sajatErtekelesek = [];
          for (const v of reviewsData) {
            if (
              v.felhId === user.id &&
              (v.pontszam !== null || (v.szoveg && v.szoveg !== ""))
            ) {
              sajatErtekelesek.push(v);
            }
          }
          sajatErtekelesek.sort(
            (a, b) => new Date(b.datum) - new Date(a.datum)
          );
          setReviews(sajatErtekelesek);
        }
      } catch (err) {
        console.error("Hiba történt:", err);
        setError("Szerver hiba. Kérlek próbáld meg később!");
      } finally {
        setLoading(false);
      }
    }

    loadProfileData();
  }, [user, token]);

  function handleStartNewAddress() {
    setAddressError("");
    setAddressSuccess("");
    setOrszag("Magyarország");
    setIranyitoszam("");
    setTelepules("");
    setKozteruletNev("");
    setKozteruletTipus("");
    setHazszam("");
    setEpulet("");
    setEmelet("");
    setAjto("");
    setAdoszam("");
    setEditingAddressId("new");
  }

  function handleStartEditAddress(addr) {
    setAddressError("");
    setAddressSuccess("");
    setOrszag(addr.orszag || "Magyarország");
    setIranyitoszam(addr.iranyitoszam || "");
    setTelepules(addr.telepules || "");
    setKozteruletNev(addr.kozteruletNev || "");
    setKozteruletTipus(addr.kozteruletTipus || "");
    setHazszam(addr.hazszam || "");
    setEpulet(addr.epulet || "");
    setEmelet(addr.emelet || "");
    setAjto(addr.ajto || "");
    setAdoszam(addr.adoszam || "");
    setEditingAddressId(addr.id);
  }

  function handleCancelEditAddress() {
    setEditingAddressId(null);
    setAddressError("");
  }

  async function handleSaveAddress(e) {
    e.preventDefault();
    setAddressError("");
    setAddressSuccess("");

    if (
      orszag === "" ||
      iranyitoszam === "" ||
      telepules === "" ||
      kozteruletNev === "" ||
      kozteruletTipus === "" ||
      hazszam === ""
    ) {
      setAddressError("Kérlek, töltsd ki az összes kötelező (*) címmezőt!");
      return;
    }

    const payload = {
      felhId: user.id,
      orszag: orszag,
      telepules: telepules,
      iranyitoszam: iranyitoszam,
      kozteruletNev: kozteruletNev,
      kozteruletTipus: kozteruletTipus,
      hazszam: hazszam,
      epulet: epulet === "" ? null : epulet,
      emelet: emelet === "" ? null : emelet,
      ajto: ajto === "" ? null : ajto,
      adoszam: adoszam === "" ? null : adoszam,
    };

    setAddressSaving(true);
    try {
      let url = API_URL + "/Cim/" + editingAddressId;
      let method = "PUT";
      if (editingAddressId === "new") {
        url = API_URL + "/Cim";
        method = "POST";
      }

      const res = await fetch(url, {
        method: method,
        headers: {
          "Content-Type": "application/json",
          Authorization: "Bearer " + token,
        },
        body: JSON.stringify(payload),
      });

      if (!res.ok) {
        const msg = await res.text();
        setAddressError(
          msg || "Nem sikerült menteni a címet (hibakód: " + res.status + ")."
        );
        return;
      }

      const listRes = await fetch(API_URL + "/Cim", {
        headers: {
          Authorization: "Bearer " + token,
        },
      });
      if (listRes.ok) {
        const listData = await listRes.json();
        const sajatCimek = [];
        for (const c of listData) {
          if (c.felhId === user.id) {
            sajatCimek.push(c);
          }
        }
        setAddresses(sajatCimek);
      }

      setEditingAddressId(null);
      setAddressSuccess("A cím sikeresen mentve!");
    } catch (err) {
      console.error("Hiba történt:", err);
      setAddressError("Szerver hiba. Kérlek próbáld meg később!");
    } finally {
      setAddressSaving(false);
    }
  }

  if (!user || !token) {
    return (
      <section className="profilePage">
        <div className="profileCard">
          <h2>Fiók</h2>
          <p className="profileEmptyText">
            A fiók megtekintéséhez kérlek jelentkezz be!
          </p>
          <button
            type="button"
            className="profilePrimaryBtn"
            onClick={() => setActivePage("login")}
          >
            Bejelentkezés
          </button>
        </div>
      </section>
    );
  }

  const displayUser = profileData || user;
  let fullName = "Nincs megadva";
  if (displayUser.vezeteknev && displayUser.keresztnev) {
    fullName = displayUser.vezeteknev + " " + displayUser.keresztnev;
  }

  return (
    <section className="profilePage">
      <div className="profileGrid">
        <div className="profileLeftColumn">
          <div className="profileCard">
            <h2>Felhasználói adatok</h2>
            <div className="profileInfoList">
              <p>
                <strong>Teljes név:</strong> {fullName}
              </p>
              <p>
                <strong>E-mail cím:</strong> {displayUser.email || "-"}
              </p>
              <p>
                <strong>Telefonszám:</strong>{" "}
                {displayUser.telefonszam || "Nincs megadva"}
              </p>
            </div>
            <div className="profileActions">
              <button
                type="button"
                className="profileSecondaryBtn"
                onClick={() => setActivePage("parts")}
              >
                Alkatrészek böngészése
              </button>
              <button
                type="button"
                className="profileLogoutBtn"
                onClick={onLogout}
              >
                Kijelentkezés
              </button>
            </div>
          </div>

          <div className="profileCard">
            <div className="profileCardHeaderRow">
              <h2>Címeim</h2>
              <button
                type="button"
                className="profileSmallBtn"
                onClick={handleStartNewAddress}
              >
                + Új cím
              </button>
            </div>

            {addressSuccess && (
              <div className="profileSuccess">{addressSuccess}</div>
            )}
            {addressError && (
              <div className="profileError">{addressError}</div>
            )}

            {editingAddressId !== null && (
              <form onSubmit={handleSaveAddress} className="profileAddressForm">
                <h3>
                  {editingAddressId === "new"
                    ? "Új cím hozzáadása"
                    : "Cím módosítása"}
                </h3>
                <div className="profileFormGrid">
                  <label>
                    Ország *
                    <input
                      type="text"
                      value={orszag}
                      onChange={(e) => setOrszag(e.target.value)}
                    />
                  </label>
                  <label>
                    Irányítószám *
                    <input
                      type="text"
                      value={iranyitoszam}
                      onChange={(e) => setIranyitoszam(e.target.value)}
                    />
                  </label>
                  <label>
                    Település *
                    <input
                      type="text"
                      value={telepules}
                      onChange={(e) => setTelepules(e.target.value)}
                    />
                  </label>
                  <label>
                    Közterület neve *
                    <input
                      type="text"
                      value={kozteruletNev}
                      onChange={(e) => setKozteruletNev(e.target.value)}
                    />
                  </label>
                  <label>
                    Közterület típusa *
                    <input
                      type="text"
                      placeholder="pl. utca, út, tér"
                      value={kozteruletTipus}
                      onChange={(e) => setKozteruletTipus(e.target.value)}
                    />
                  </label>
                  <label>
                    Házszám *
                    <input
                      type="text"
                      value={hazszam}
                      onChange={(e) => setHazszam(e.target.value)}
                    />
                  </label>
                  <label>
                    Épület
                    <input
                      type="text"
                      value={epulet}
                      onChange={(e) => setEpulet(e.target.value)}
                    />
                  </label>
                  <label>
                    Emelet
                    <input
                      type="text"
                      value={emelet}
                      onChange={(e) => setEmelet(e.target.value)}
                    />
                  </label>
                  <label>
                    Ajtó
                    <input
                      type="text"
                      value={ajto}
                      onChange={(e) => setAjto(e.target.value)}
                    />
                  </label>
                  <label>
                    Adószám
                    <input
                      type="text"
                      value={adoszam}
                      onChange={(e) => setAdoszam(e.target.value)}
                    />
                  </label>
                </div>
                <div className="profileFormActions">
                  <button
                    type="submit"
                    className="profilePrimaryBtn"
                    disabled={addressSaving}
                  >
                    {addressSaving ? "Mentés..." : "Mentés"}
                  </button>
                  <button
                    type="button"
                    className="profileSecondaryBtn"
                    onClick={handleCancelEditAddress}
                  >
                    Mégse
                  </button>
                </div>
              </form>
            )}

            {addresses.length === 0 ? (
              <p className="profileEmptyText">Még nincs mentett címed.</p>
            ) : (
              <div className="profileAddressesList">
                {addresses.map((addr) => (
                  <div key={addr.id} className="profileAddressItem">
                    <div className="profileAddressText">
                      <p className="profileAddressMain">
                        {addr.iranyitoszam} {addr.telepules},{" "}
                        {addr.kozteruletNev} {addr.kozteruletTipus}{" "}
                        {addr.hazszam}
                        {addr.epulet ? " " + addr.epulet + " ép." : ""}
                        {addr.emelet ? " " + addr.emelet + ". em." : ""}
                        {addr.ajto ? " " + addr.ajto + ". ajtó" : ""}
                      </p>
                      <p className="profileAddressSub">
                        {addr.orszag}
                        {addr.adoszam ? " • Adószám: " + addr.adoszam : ""}
                      </p>
                    </div>
                    <button
                      type="button"
                      className="profileSmallBtn"
                      onClick={() => handleStartEditAddress(addr)}
                    >
                      Módosítás
                    </button>
                  </div>
                ))}
              </div>
            )}
          </div>
        </div>

        <div className="profileRightColumn">
          <div className="profileCard">
            <h2>Korábbi rendeléseim</h2>

            {error && <div className="profileError">{error}</div>}

            {loading ? (
              <p className="profileEmptyText">Rendelések betöltése...</p>
            ) : orders.length === 0 ? (
              <div className="profileEmptyBlock">
                <p className="profileEmptyText">
                  Még nincs leadott rendelésed.
                </p>
                <button
                  type="button"
                  className="profilePrimaryBtn"
                  onClick={() => setActivePage("parts")}
                >
                  Alkatrészek böngészése
                </button>
              </div>
            ) : (
              <div className="profileOrdersList">
                {orders.map((order, index) => {
                  const sorszam = orders.length - index;
                  const itemsForOrder = [];
                  for (const item of orderItems) {
                    if (item.rendId === order.id) {
                      itemsForOrder.push(item);
                    }
                  }

                  return (
                    <div key={order.id} className="profileOrderItem">
                      <div className="profileOrderHeader">
                        <span className="profileOrderId">
                          {sorszam}. rendelés
                        </span>
                        <span className="profileOrderStatus">
                          {order.statusz}
                        </span>
                      </div>

                      <div className="profileOrderMeta">
                        <p>
                          <strong>Dátum:</strong>{" "}
                          {order.rendelesDatum
                            ? new Date(order.rendelesDatum).toLocaleString(
                                "hu-HU"
                              )
                            : "Nincs megadva"}
                        </p>
                        <p>
                          <strong>Fizetési mód:</strong>{" "}
                          {order.fizetesiMod || "-"}
                        </p>
                        <p>
                          <strong>Szállítási mód:</strong>{" "}
                          {order.szallitasiMod || "-"}
                        </p>
                        <p>
                          <strong>Nettó összeg:</strong>{" "}
                          {Number(order.nettoOsszeg).toLocaleString("hu-HU")} Ft
                        </p>
                        <p className="profileOrderBrutto">
                          <strong>Bruttó összeg:</strong>{" "}
                          {Number(order.bruttoOsszeg).toLocaleString("hu-HU")}{" "}
                          Ft
                        </p>
                      </div>

                      {itemsForOrder.length > 0 && (
                        <div className="profileOrderSubItems">
                          <strong>Rendelt tételek:</strong>
                          <ul>
                            {itemsForOrder.map((t) => (
                              <li key={t.rendId + "-" + t.alkId}>
                                {t.alkatresz?.nev || "Alkatrész #" + t.alkId} –{" "}
                                {t.mennyiseg} db
                              </li>
                            ))}
                          </ul>
                        </div>
                      )}
                    </div>
                  );
                })}
              </div>
            )}
          </div>

          <div className="profileCard">
            <h2>Értékelt termékeim</h2>

            {loading ? (
              <p className="profileEmptyText">Értékelések betöltése...</p>
            ) : reviews.length === 0 ? (
              <p className="profileEmptyText">
                Még nem értékeltél egyetlen terméket sem.
              </p>
            ) : (
              <div className="profileReviewsList">
                {reviews.map((review) => (
                  <div
                    key={review.felhId + "-" + review.alkId}
                    className="profileReviewItem"
                  >
                    <div className="profileReviewHeader">
                      <span className="profileReviewProduct">
                        {review.alkatresz?.nev ||
                          "Alkatrész #" + review.alkId}
                      </span>
                      <div className="profileReviewBadges">
                        {review.kedvencnekJelol && (
                          <span className="profileFavoriteBadge">Kedvenc</span>
                        )}
                        <span className="profileRatingBadge">
                          {review.pontszam !== null
                            ? "Pontszám: " + review.pontszam + " / 5 ★"
                            : "Szöveges vélemény"}
                        </span>
                      </div>
                    </div>
                    <p className="profileReviewText">
                      {review.szoveg || "Nincs szöveges vélemény."}
                    </p>
                    <p className="profileReviewDate">
                      <strong>Dátum:</strong>{" "}
                      {review.datum
                        ? new Date(review.datum).toLocaleDateString("hu-HU")
                        : "-"}
                    </p>
                  </div>
                ))}
              </div>
            )}
          </div>
        </div>
      </div>
    </section>
  );
}

export default Profile;
