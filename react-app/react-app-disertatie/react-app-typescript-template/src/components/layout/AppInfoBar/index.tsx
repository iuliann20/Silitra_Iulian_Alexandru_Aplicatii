import { AppBar } from "@mui/material";
import AccountCircleIcon from "@mui/icons-material/AccountCircle";
import { CustomText } from "../../common/CustomText";
import { getUserLocalStorage } from "../../../store/browser/getItem";
import { Colors } from "../../../constants/Colors";

export const AppInfoBar = () => {
  const user = getUserLocalStorage();
  return (
    <AppBar
      sx={{
        width: "100%",
        paddingX: 2,
        paddingY: 1,
        flexDirection: "row",
        justifyContent: "flex-end",
        alignItems: "center",
        gap: 1,
        backgroundColor: "transparent",
      }}
      color="transparent"
      position="static"
      elevation={0}
      variant="outlined"
      data-testid="app-info-bar"
    >
      <AccountCircleIcon sx={{ color: Colors.blue }} />
      <CustomText variant="h6" noWrap component="div" color="blue">
        {user?.email}
      </CustomText>
    </AppBar>
  );
};
