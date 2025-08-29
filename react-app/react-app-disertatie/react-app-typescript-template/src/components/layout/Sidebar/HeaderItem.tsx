import { Box, IconButton } from "@mui/material";
import BlurOnIcon from "@mui/icons-material/BlurOn";
import { Colors } from "../../../constants/Colors";
import { CustomText } from "../../common/CustomText";
import ArrowBackIosNewIcon from "@mui/icons-material/ArrowBackIosNew";
import ArrowForwardIosIcon from "@mui/icons-material/ArrowForwardIos";

type Props = {
  shrink: boolean;
  setOpenBar: (arg: any) => any;
};

export const HeaderItem = ({ shrink, setOpenBar }: Props) => {
  const handleSetOpenBar = () => setOpenBar((prevState: boolean) => !prevState);

  return (
    <Box
      display="flex"
      alignItems="center"
      justifyContent="center"
      padding={1}
      height="2rem"
    >
      <Box
        display={"flex"}
        alignItems="center"
        justifyContent="flex-start"
        gap={1}
        flex={1}
      >
        <BlurOnIcon sx={{ color: Colors.purple, fontSize: "2rem" }} />
        {!shrink && (
          <CustomText
            fontSize="15"
            fontWeight="bold"
            color="white"
            letterSpacing={2}
          >
            E-Commerce
          </CustomText>
        )}
      </Box>
      <IconButton
        sx={{ color: Colors.purple }}
        onClick={handleSetOpenBar}
        size="small"
        data-testid="button"
      >
        {shrink ? (
          <ArrowForwardIosIcon fontSize="small" />
        ) : (
          <ArrowBackIosNewIcon fontSize="small" />
        )}
      </IconButton>
    </Box>
  );
};
