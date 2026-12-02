pluginManagement { repositories { google(); mavenCentral(); gradlePluginPortal() }
    plugins {
        kotlin("jvm") version "2.3.10"
    }
}
dependencyResolutionManagement { repositoriesMode.set(RepositoriesMode.FAIL_ON_PROJECT_REPOS); repositories { google(); mavenCentral() } }
rootProject.name = "FutbolAula"
include(":app")
