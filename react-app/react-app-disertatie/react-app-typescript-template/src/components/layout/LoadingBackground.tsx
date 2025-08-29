import { Box, LinearProgress, Modal } from "@mui/material";
import { useAppSelector } from "../../hooks/useAppSelector";
import { Colors } from "../../constants/Colors";

type Props = {
  forceShow?: boolean;
};

const LoadingBackground = ({ forceShow = false }: Props) => {
  const { show } = useAppSelector((state) => state.app.loadingBackground);

  const showModal = Boolean(forceShow || show);

  return (
    <Modal
      open={showModal}
      sx={{
        display: "flex",
        alignItems: "flex-start",
        justifyContent: "center",
        backgroundColor: Colors.modalBackground,
      }}
    >
      <Box width="100%" color={Colors.purple}>
        <LinearProgress
          color="inherit"
          data-testid="loading-background"
          sx={{ width: "100%", height: "0.5rem" }}
        />
      </Box>
    </Modal>
  );
};

export default LoadingBackground;
