import { Alert, Slide, Snackbar, SnackbarProps } from "@mui/material";
import { TransitionProps } from "@mui/material/transitions";

type Props = SnackbarProps & {
  message: string | null;
  type: "error" | "success" | null;
};

export const CustomMessage = ({ message, type, ...props }: Props) => {
  const transition: {
    open: boolean;
    Transition: React.ComponentType<
      TransitionProps & {
        children: React.ReactElement<any, any>;
      }
    >;
  } = {
    open: true,
    Transition: Slide,
  };

  return (
    <Snackbar
      open={true}
      anchorOrigin={{ vertical: "top", horizontal: "center" }}
      TransitionComponent={transition.Transition}
      key={transition.Transition.name}
      sx={{ position: "relative", width: "100%" }}
      {...props}
    >
      <Alert severity={type ?? "info"} sx={{ width: "100%" }}>
        {message}
      </Alert>
    </Snackbar>
  );
};
