import {
  List,
  ListItem,
  ListItemButton,
  ListItemIcon,
  ListItemText,
} from "@mui/material";
import { CustomText } from "../../common/CustomText";
import { sidebarData } from "./data";
import { Colors } from "../../../constants/Colors";
import { useNavigate } from "react-router-dom";

type Props = {
  shrink: boolean;
};

export const SidebarButtons = ({ shrink }: Props) => {
  const navigate = useNavigate();
  const items = sidebarData(null);

  return (
    <List dense>
      {items
        .filter((item) => item.isVisible)
        .map((item, index) => (
          <ListItem key={index} disablePadding>
            <ListItemButton
              onClick={() => {
                if (item.onClick) item.onClick();
                else if (item.route) navigate(item.route);
              }}
              data-testid={"button-" + index}
            >
              <ListItemIcon sx={{ minWidth: 35 }}>
                <item.Icon htmlColor={Colors.white} />
              </ListItemIcon>

              {!shrink && (
                <ListItemText
                  primary={
                    <CustomText fontSize={13} letterSpacing={1} color="white">
                      {item.name}
                    </CustomText>
                  }
                />
              )}
            </ListItemButton>
          </ListItem>
        ))}
    </List>
  );
};
