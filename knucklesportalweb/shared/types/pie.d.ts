declare module "@justeattakeaway/pie-icons" {
  type PieIcon = {
    toSvg: (attrs?: Record<string, string>) => string;
  };

  type PieIcons = {
    icons: Record<string, PieIcon>;
  };

  const pieIcons: PieIcons & {
    default?: PieIcons;
  };

  export default pieIcons;
}
