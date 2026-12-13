import { useState } from "react";
import "./partGrid.css";

function PartGrid({
  products = [],
  loading = false,
  error = "",
  onAddToCart,
}) {
  const [addedId, setAddedId] = useState(null);

  function handleAdd(item) {
    if (onAddToCart) {
      onAddToCart(item);
      setAddedId(item.id);
      setTimeout(() => {
        setAddedId(null);
      }, 1500);
    }
  }

  if (loading) {
    return (
      <div className="partGridContainer">
        <p className="partGridMessage">Termékek betöltése...</p>
      </div>
    );
  }

  if (error) {
    return (
      <div className="partGridContainer">
        <p className="partGridError">{error}</p>
      </div>
    );
  }

  if (products.length === 0) {
    return (
      <div className="partGridContainer">
        <p className="partGridMessage">Jelenleg nincs megjeleníthető termék.</p>
      </div>
    );
  }

  return (
    <div className="partGridContainer">
      <div className="partGrid">
        {products.map((item) => {
          const bruttoAr = Math.round(item.nettoAr * (1 + item.afa / 100));
          const outOfStock = item.keszlet <= 0;
          const isAdded = addedId === item.id;

          let gombSzoveg = "Kosárba tesz";
          if (outOfStock) {
            gombSzoveg = "Elfogyott";
          } else if (isAdded) {
            gombSzoveg = "Hozzáadva!";
          }

          return (
            <div key={item.id} className="partCard">
              <div className="partCardCategory">
                {item.kategoria?.nev || "Alkatrész"}
              </div>
              <h3 className="partCardTitle">{item.nev}</h3>
              <p
                className={outOfStock ? "partCardStock out" : "partCardStock"}
              >
                {outOfStock ? "Elfogyott" : `Raktáron: ${item.keszlet} db`}
              </p>
              <div className="partCardPriceBlock">
                <div className="partCardBrutto">
                  {bruttoAr.toLocaleString("hu-HU")} Ft
                </div>
                <div className="partCardNetto">
                  Nettó: {item.nettoAr.toLocaleString("hu-HU")} Ft + {item.afa}
                  % ÁFA
                </div>
              </div>
              <button
                type="button"
                className={isAdded ? "partCardButton added" : "partCardButton"}
                disabled={outOfStock}
                onClick={() => handleAdd(item)}
              >
                {gombSzoveg}
              </button>
            </div>
          );
        })}
      </div>
    </div>
  );
}

export default PartGrid;
