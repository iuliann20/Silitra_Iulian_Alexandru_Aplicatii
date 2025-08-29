import { ComponentType } from "react";
import HomeIcon from "@mui/icons-material/Home";
import AdminPanelSettingsIcon from "@mui/icons-material/AdminPanelSettings";
import AccountCircleIcon from "@mui/icons-material/AccountCircle";
import LocationOnIcon from "@mui/icons-material/LocationOn";
import PasswordIcon from "@mui/icons-material/Password";
import LogoutIcon from "@mui/icons-material/Logout";
import { default as ReceiptLongOutlinedIcon } from "@mui/icons-material/ReceiptLongOutlined";
import { Routes } from "../../../constants/routes";
import { Roles } from "../../../constants/Roles";
import { logout } from "../../../utils/functions";

type SidebarItem = {
  name: string;
  route?: string;
  Icon: ComponentType<any>;
  isVisible: boolean;
  onClick?: () => void;
};

export const sidebarData = (userRole?: string | null): Array<SidebarItem> => [
  {
    name: "Home",
    route: Routes.default,
    Icon: HomeIcon,
    isVisible: true,
  },
  {
    name: "Catalog",
    route: Routes.catalog,
    Icon: HomeIcon,
    isVisible: true,
  },
  {
    name: "Administration",
    route: Routes.administration,
    Icon: AdminPanelSettingsIcon,
    isVisible: true,
  },
  {
    name: "Profile",
    route: Routes.accountProfile,
    Icon: AccountCircleIcon,
    isVisible: true,
  },
  {
    name: "Orders",
    route: Routes.orders,
    Icon: ReceiptLongOutlinedIcon,
    isVisible: true,
  },
  {
    name: "Addresses",
    route: Routes.accountAddresses,
    Icon: LocationOnIcon,
    isVisible: true,
  },
  {
    name: "Cart",
    route: Routes.cart,
    Icon: HomeIcon, // sau ShoppingCartOutlined din MUI dacă vrei: import ShoppingCartOutlinedIcon
    isVisible: true,
  },
  {
    name: "Password",
    route: Routes.accountPassword,
    Icon: PasswordIcon,
    isVisible: true,
  },
  {
    name: "Products (Admin)",
    route: Routes.adminProducts,
    Icon: AdminPanelSettingsIcon,
    isVisible: true,
  },
  {
    name: "Categories (Admin)",
    route: Routes.adminCategories,
    Icon: AdminPanelSettingsIcon,
    isVisible: true,
  },
  {
    name: "Reviews (Admin)",
    route: Routes.adminReviews,
    Icon: AdminPanelSettingsIcon,
    isVisible: true,
  },

  {
    name: "Orders (Admin)",
    route: Routes.adminOrders,
    Icon: AdminPanelSettingsIcon,
    isVisible: true,
  },
  {
    name: "Logout",
    Icon: LogoutIcon,
    isVisible: true,
    onClick: () => logout(),
  },
];
