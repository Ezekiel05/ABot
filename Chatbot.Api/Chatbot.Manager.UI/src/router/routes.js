import DashboardLayout from "@/layout/dashboard/DashboardLayout.vue";
// GeneralViews
import NotFound from "@/pages/NotFoundPage.vue";

// Admin pages
const Messages = () => import(/* webpackChunkName: "dashboard" */"@/pages/Messages.vue");
const Intents = () => import(/* webpackChunkName: "dashboard" */"@/pages/Intents.vue");
const Feedback = () => import(/* webpackChunkName: "dashboard" */"@/pages/Feedback.vue");
const Price = () => import(/* webpackChunkName: "dashboard" */"@/pages/Price.vue");
const Dashboard = () => import(/* webpackChunkName: "dashboard" */"@/pages/Dashboard.vue");
const Icons = () => import(/* webpackChunkName: "common" */ "@/pages/Icons.vue");

const routes = [
  {
    path: "/",
    component: DashboardLayout,
    redirect: "/Messages",
    children: [
      {
        path: "Messages",
        name: "Messages",
        component: Messages
      },
      {
        path: "Intents",
        name: "Intents",
        component: Intents
      },
      {
        path: "Feedback",
        name: "Feedback",
        component: Feedback
      },
      // {
      //   path: "token",
      //   name: "token",
      //   component: Token
      // },
      // {
      //   path: "currency",
      //   name: "currency",
      //   component: Currency
      // },
      // {
      //   path: "price",
      //   name: "price",
      //   component: Price
      // },
      // {
      //   path: "dashboard",
      //   name: "dashboard",
      //   component: Dashboard
      // },
      // {
      //   path: "icons",
      //   name: "icons",
      //   component: Icons
      // }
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
