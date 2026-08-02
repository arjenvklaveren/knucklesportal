declare module "@justeattakeaway/pie-icons-react/dist/*" {
  import type { SVGProps } from "react";

  type PieIconProps = SVGProps<SVGSVGElement> & {
    size?: "xxs" | "xs" | "s" | "m" | "l" | "xl" | "xxl" | number | string;
  };

  const PieIcon: (props: PieIconProps) => JSX.Element;

  export default PieIcon;
}
