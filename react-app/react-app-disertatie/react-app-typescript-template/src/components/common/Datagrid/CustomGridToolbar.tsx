import {
  GridToolbarContainer,
  GridToolbarContainerProps,
} from "@mui/x-data-grid";

type Props = GridToolbarContainerProps;

export const CustomGridToolbar = ({ children, sx, ...props }: Props) => {
  return (
    <GridToolbarContainer sx={{ p: 1, ...sx }} {...props}>
      {children}
    </GridToolbarContainer>
  );
};
