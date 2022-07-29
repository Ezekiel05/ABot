import DashboardLayout from "@/layout/dashboard/DashboardLayout.vue";
// GeneralViews
import NotFound from "@/pages/NotFoundPage.vue";

// Admin pages
const LogsDashboard = () => import(/* webpackChunkName: "dashboard" */"@/pages/LogsDashboard.vue");
const Logger = () => import(/* webpackChunkName: "dashboard" */"@/pages/Logger.vue");
const Token = () => import(/* webpackChunkName: "dashboard" */"@/pages/Token.vue");
const Currency = () => import(/* webpackChunkName: "dashboard" */"@/pages/Currency.vue");
const Price = () => import(/* webpackChunkName: "dashboard" */"@/pages/Price.vue");
const Dashboard = () => import(/* webpackChunkName: "dashboard" */"@/pages/Dashboard.vue");
const Icons = () => import(/* webpackChunkName: "common" */ "@/pages/Icons.vue");

const routes = [
  {
    path: "/",
    component: DashboardLayout,
    redirect: "/logs-dashboard",
    children: [
      {
        path: "logs-dashboard",
        name: "Logs Dashboard",
        component: LogsDashboard
      },
      {
        path: "logger",
        name: "logger",
        component: Logger
      },
      {
        path: "token",
        name: "token",
        component: Token
      },
      {
        path: "currency",
        name: "currency",
        component: Currency
      },
      {
        path: "price",
        name: "price",
        component: Price
      },
      {
        path: "dashboard",
        name: "dashboard",
        component: Dashboard
      },
      {
        path: "icons",
        name: "icons",
        component: Icons
      }
    ]
  },
  { path: "*", component: NotFound },
];

/**
 * Asynchronously load view (Webpack Lazy loading compatible)
 * The specified component must be inside the Views folder
 * @param  {string} name  the filename (basename) of the view to load.
function view(name) {
   var res= require('../components/Dashboard/Views/' + name + '.vue');
   return res;
};**/

export default routes;
