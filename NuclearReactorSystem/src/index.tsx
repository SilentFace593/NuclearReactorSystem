import { ModRegistrar } from "cs2/modding";
import { createElement } from "react";
import { NuclearReactorSection } from "./components/NuclearReactorPanel";
import { ReactorAlertIcon } from "./components/ReactorAlertIcon";

const register: ModRegistrar = (moduleRegistry) => {
  const InfoSection = moduleRegistry.registry.get(
    "game-ui/game/components/selected-info-panel/shared-components/info-section/info-section.tsx"
  )?.["InfoSection"];

  moduleRegistry.extend(
    "game-ui/game/components/selected-info-panel/selected-info-sections/selected-info-sections.tsx",
    "selectedInfoSectionComponents",
    (original: any) => {
      const originalElectricitySection = original["Game.UI.InGame.ElectricitySection"];

      const WrappedElectricitySection = (props: any) => {
        return createElement(
          "div",
          null,
          originalElectricitySection ? createElement(originalElectricitySection, props) : null,
          createElement(NuclearReactorSection(InfoSection), props)
        );
      };

      return {
        ...original,
        "Game.UI.InGame.ElectricitySection": WrappedElectricitySection,
      };
    }
  );

  moduleRegistry.append("GameTopLeft", ReactorAlertIcon);
};

export default register;