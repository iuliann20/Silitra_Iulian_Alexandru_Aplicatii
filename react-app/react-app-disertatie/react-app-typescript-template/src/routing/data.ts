import React from "react";
import { Routes } from "../constants/routes";
import { Roles } from "../constants/Roles";

const HomePage = React.lazy(() => import("../pages/home"));
const AdministrationPage = React.lazy(() => import("../pages/administration"));
const LoginPage = React.lazy(() => import("../pages/auth/login"));
const RegisterPage = React.lazy(() => import("../pages/auth/register"));
const ProfilePage = React.lazy(() => import("../pages/account/profile"));
const AddressesPage = React.lazy(() => import("../pages/account/addresses"));
const PasswordPage = React.lazy(() => import("../pages/account/password"));
const CheckoutPage = React.lazy(() => import("../pages/checkout"));
const MyOrdersPage = React.lazy(() => import("../pages/orders"));
const OrderDetailPage = React.lazy(() => import("../pages/orders/detail"));
const AdminOrdersPage = React.lazy(() => import("../pages/administration/orders"));
const CatalogPage = React.lazy(() => import("../pages/catalog"));
const ProductDetailPage = React.lazy(() => import("../pages/product"));
const AdminProductsPage = React.lazy(() => import("../pages/administration/products"));
const AdminCategoriesPage = React.lazy(() => import("../pages/administration/categories"));
const AdminReviewsPage = React.lazy(() => import("../pages/administration/reviews"));
const CartPage = React.lazy(() => import("../pages/cart"));

type RouteModel = {
  route: string;
  PageComponent: React.LazyExoticComponent<() => JSX.Element>;
  isAllowed: boolean;
};

export const routesData = (userRole?: string | null): Array<RouteModel> => [
  { route: Routes.default, PageComponent: HomePage, isAllowed: true },
  { route: Routes.adminCategories, PageComponent: AdminCategoriesPage, isAllowed: true },
  { route: Routes.cart, PageComponent: CartPage, isAllowed: true },
  { route: Routes.checkout, PageComponent: CheckoutPage, isAllowed: true },
  { route: Routes.orders, PageComponent: MyOrdersPage, isAllowed: true },
  { route: Routes.orderDetail, PageComponent: OrderDetailPage, isAllowed: true },
  { route: Routes.adminOrders, PageComponent: AdminOrdersPage, isAllowed: true },
  { route: Routes.adminProducts, PageComponent: AdminProductsPage, isAllowed: true },
  { route: Routes.adminReviews, PageComponent: AdminReviewsPage, isAllowed: true },
  { route: Routes.administration, PageComponent: AdministrationPage, isAllowed: userRole === Roles.administrator },
  { route: Routes.authLogin, PageComponent: LoginPage, isAllowed: true },
  { route: Routes.authRegister, PageComponent: RegisterPage, isAllowed: true },
  { route: Routes.accountProfile, PageComponent: ProfilePage, isAllowed: true },
  { route: Routes.accountAddresses, PageComponent: AddressesPage, isAllowed: true },
  { route: Routes.accountPassword, PageComponent: PasswordPage, isAllowed: true },

  { route: Routes.catalog, PageComponent: CatalogPage, isAllowed: true },
  { route: Routes.productDetail, PageComponent: ProductDetailPage, isAllowed: true },
];
