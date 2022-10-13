<template>
  <div class="wrapper">
    <side-bar>
      <template slot="links">
        <sidebar-link to="/Messages" :name="$t('Messages')" icon="tim-icons icon-chat-33"/>
        <sidebar-link to="/Intents" :name="$t('Intents')" icon="tim-icons icon-tv-2"/>
        <sidebar-link to="/Feedback" :name="$t('Feedback')" icon="tim-icons icon-paper"/>
        <!-- <sidebar-link to="/token" :name="$t('token')" icon="tim-icons icon-coins"/>
        <sidebar-link to="/currency" :name="$t('currency')" icon="tim-icons icon-bank"/>
        <sidebar-link to="/price" :name="$t('price')" icon="tim-icons icon-money-coins"/>
        <sidebar-link to="/dashboard" :name="$t('sidebar.dashboard')" icon="tim-icons icon-chart-pie-36"/>
        <sidebar-link to="/icons" :name="$t('sidebar.icons')" icon="tim-icons icon-atom"/> -->
      </template>
    </side-bar>
    <div class="main-panel">
      <top-navbar></top-navbar>

      <dashboard-content @click.native="toggleSidebar">

      </dashboard-content>

      <content-footer></content-footer>
    </div>
  </div>
</template>
<style lang="scss">
</style>
<script>
import TopNavbar from "./TopNavbar.vue";
import ContentFooter from "./ContentFooter.vue";
import DashboardContent from "./Content.vue";
import MobileMenu from "./MobileMenu";
export default {
  components: {
    TopNavbar,
    ContentFooter,
    DashboardContent,
    MobileMenu
  },
  methods: {
    toggleSidebar() {
      if (this.$sidebar.showSidebar) {
        this.$sidebar.displaySidebar(false);
      }
    }
  }
};
</script>
