import { useState } from "react";
import { useValue, bindValue } from "cs2/api";
import nuclearIcon from "./NuclearSymbol.png";

const alertActive$ = bindValue<boolean>("nuclearReactor", "alertActive");

export const ReactorAlertIcon = () => {
  const active = useValue(alertActive$);
  const [hovered, setHovered] = useState(false);

  if (!active) return null;

  return (
   <div
  style={{ position: "relative", margin: "4rem" }}
  onMouseEnter={() => setHovered(true)}
  onMouseLeave={() => setHovered(false)}
>
  <div
    style={{
      width: "40rem",
      height: "40rem",
      background: "rgba(98,215,30,0.9)",
      borderRadius: "4rem",
      display: "flex",
      alignItems: "center",
      justifyContent: "center",
      cursor: "pointer",
    }}
  >
    <img
      src={nuclearIcon}
      alt="Alerte réacteur nucléaire"
      style={{ width: "35rem", height: "35rem" }}
    />
  </div>

  {hovered && (
    <div
      style={{
        position: "absolute",
        top: "100%",
        left: "0",
        marginTop: "6rem",
        background: "rgba(20,20,20,0.95)",
        color: "white",
        padding: "6rem 10rem",
        borderRadius: "4rem",
        fontSize: "13rem",
        whiteSpace: "nowrap",
        boxShadow: "0 2rem 8rem rgba(0,0,0,0.5)",
        zIndex: 10000,
      }}
    >
      A nuclear reactor is critical (≤10% efficiency)
    </div>
  )}
</div>
  );
};