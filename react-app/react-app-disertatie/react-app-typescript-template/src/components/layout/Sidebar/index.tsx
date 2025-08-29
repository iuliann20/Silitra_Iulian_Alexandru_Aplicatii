import { HeaderItem } from "./HeaderItem";
import { FooterItem } from "./FooterItem";
import { Divider, useMediaQuery, useTheme } from "@mui/material";
import { useEffect, useState } from "react";
import { StyledDrawer } from "./StyledDrawer";
import { SidebarButtons } from "./SidebarButtons";
import { Colors } from "../../../constants/Colors";

export default function Sidebar() {
  const [open, setOpen] = useState<boolean>(true);
  const theme = useTheme();
  const isSmallScreen = useMediaQuery(theme.breakpoints.down("sm"));

  useEffect(() => {
    isSmallScreen ? setOpen(false) : setOpen(true);
  }, [isSmallScreen]);

  return (
    <StyledDrawer open={open} variant="permanent" data-testid="sidebar">
      <HeaderItem shrink={!open} setOpenBar={setOpen} />
      <Divider
        flexItem
        variant="fullWidth"
        sx={{ backgroundColor: Colors.white, opacity: "0.2" }}
      />
      <SidebarButtons shrink={!open} />
      <Divider
        flexItem
        variant="middle"
        sx={{ backgroundColor: Colors.white, opacity: "0.2" }}
      />
      <FooterItem shrink={!open} />
    </StyledDrawer>
  );
}
