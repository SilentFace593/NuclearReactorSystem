import { Component } from "react";
import { bindValue, trigger, useValue } from "cs2/api";
import { useLocalization } from "cs2/l10n";
import { useState, useEffect } from "react";

// État de pliage externe au composant, persiste même si le composant est remonté
let collapsedState = false;
const collapsedListeners: Array<(v: boolean) => void> = [];

function setGlobalCollapsed(value: boolean) {
  collapsedState = value;
  collapsedListeners.forEach((listener) => listener(value));
}

function useGlobalCollapsed(): [boolean, (value: boolean) => void] {
  const [value, setValue] = useState(collapsedState);

  useEffect(() => {
    collapsedListeners.push(setValue);
    return () => {
      const idx = collapsedListeners.indexOf(setValue);
      if (idx !== -1) collapsedListeners.splice(idx, 1);
    };
  }, []);

  return [value, setGlobalCollapsed];
}

interface ReactorInfo {
  index: number;
  efficiency: number;
  status: number; // 0 = Running, 1 = Renovating, 2 = Destroyed
  rebuildCost: number;
  canAffordRebuild: boolean;
}

const panelVisible$ = bindValue<boolean>("nuclearReactor", "panelVisible");
const reactorsData$ = bindValue<ReactorInfo[]>("nuclearReactor", "reactorsData");

class SafeBoundary extends Component<{ children: any }, { crashed: boolean }> {
  constructor(props: any) {
    super(props);
    this.state = { crashed: false };
  }
  static getDerivedStateFromError() {
    return { crashed: true };
  }
  render() {
    if (this.state.crashed) return null;
    return this.props.children;
  }
}

const ReactorCard = ({ reactor, t }: { reactor: ReactorInfo; t: (key: string, fallback: string) => string }) => {
  const canRenovate = reactor.status === 0;
  const canRebuild = reactor.status === 2 && reactor.canAffordRebuild;
  const isBlockedByFunds = reactor.status === 2 && !reactor.canAffordRebuild;

  const statusLabel = (status: number) => {
    switch (status) {
      case 0: return t("NuclearReactorSystem.Panel.STATUS_RUNNING", "In service");
      case 1: return t("NuclearReactorSystem.Panel.STATUS_RENOVATING", "Under renovation");
      case 2: return t("NuclearReactorSystem.Panel.STATUS_DESTROYED", "Out of service");
      default: return t("NuclearReactorSystem.Panel.STATUS_UNKNOWN", "?");
    }
  };

  const rebuildLabel = isBlockedByFunds
    ? t("NuclearReactorSystem.Panel.REBUILD_BLOCKED", "Reconstruction impossible (insufficient funds)")
    : t("NuclearReactorSystem.Panel.REBUILD_BUTTON", "Rebuild");

  const costTooltip = `${t("NuclearReactorSystem.Panel.REBUILD_COST_PREFIX", "Cost : ")}${reactor.rebuildCost.toLocaleString()} ${t("NuclearReactorSystem.Panel.CREDITS_WORD", "credits")}`;

  return (
    <div style={{
      background: "rgba(0,0,0,0.3)",
      border: "1px solid rgba(255,255,255,0.2)",
      borderRadius: "6rem",
      padding: "10rem",
      flex: 1,
      minWidth: "140rem",
    }}>
            <div style={{ fontSize: "15rem", fontWeight: "bold", marginBottom: "4rem", whiteSpace: "nowrap" }}>
        {`${t("NuclearReactorSystem.Panel.REACTOR_LABEL", "Reactor")}\u00A0${reactor.index + 1}`}
      </div>
            <div style={{ fontSize: "14rem", color: "rgba(255,255,255,0.8)", marginBottom: "8rem", whiteSpace: "nowrap" }}>
        {`${statusLabel(reactor.status)} — ${reactor.efficiency.toFixed(0)}%`}
      </div>
      <div style={{ display: "flex", gap: "6rem", flexWrap: "wrap" }}>
        <button
          disabled={!canRenovate}
          onClick={() => trigger("nuclearReactor", "renovate", reactor.index)}
          style={{
            background: canRenovate ? "rgba(70,130,220,0.85)" : "rgba(255,255,255,0.08)",
            color: "white",
            border: "none",
            borderRadius: "4rem",
            padding: "6rem 10rem",
            fontSize: "13rem",
            fontWeight: "bold",
            cursor: canRenovate ? "pointer" : "default",
            whiteSpace: "nowrap",
          }}
        >
          {t("NuclearReactorSystem.Panel.RENOVATE_BUTTON", "Renovate")}
        </button>
        <button
          disabled={!canRebuild}
          onClick={() => trigger("nuclearReactor", "rebuild", reactor.index)}
          title={costTooltip}
          style={{
            background: reactor.status === 2
              ? (canRebuild ? "rgba(220,120,50,0.85)" : "rgba(180,50,50,0.6)")
              : "rgba(255,255,255,0.08)",
            color: "white",
            border: "none",
            borderRadius: "4rem",
            padding: "6rem 10rem",
            fontSize: isBlockedByFunds ? "10rem" : "13rem",
            fontWeight: "bold",
            cursor: canRebuild ? "pointer" : "default",
            whiteSpace: "normal",
            textAlign: "center",
            lineHeight: "1.2",
            maxWidth: "130rem",
          }}
        >
          {rebuildLabel}
        </button>
      </div>
    </div>
  );
};

const NuclearReactorSectionInner = ({ InfoSection }: { InfoSection: any }) => {
  const visible = useValue(panelVisible$);
  const reactors = useValue(reactorsData$);
  const [collapsed, setCollapsed] = useGlobalCollapsed();
  const { translate } = useLocalization();
  const t = (key: string, fallback: string): string => translate(key, fallback) ?? fallback;

  if (!visible || !InfoSection || !reactors) return null;

  return (
    <InfoSection disableFoldout={true}>
      <div
        style={{
          display: "flex",
          alignItems: "center",
          justifyContent: "space-between",
          padding: "4rem 10rem",
          cursor: "pointer",
          marginBottom: "6rem",
        }}
        onClick={() => setCollapsed(!collapsed)}
      >
        <span style={{
          color: "rgba(255,255,255,0.7)",
          fontSize: "12rem",
          textTransform: "uppercase",
        }}>
          {t("NuclearReactorSystem.Panel.TITLE", "Nuclear Reactor")}
        </span>
        <span style={{
          fontSize: "12rem",
          transform: collapsed ? "rotate(-90deg)" : "rotate(0deg)",
          transition: "transform 0.2s ease",
        }}>
          ▼
        </span>
      </div>

      {!collapsed && (
        <div style={{ display: "flex", gap: "8rem" }}>
          {reactors.map((r) => <ReactorCard key={r.index} reactor={r} t={t} />)}
        </div>
      )}
    </InfoSection>
  );
};

export const NuclearReactorSection = (InfoSection: any) => (props: any) => (
  <SafeBoundary>
    <NuclearReactorSectionInner InfoSection={InfoSection} />
  </SafeBoundary>
);