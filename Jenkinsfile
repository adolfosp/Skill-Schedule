// Continuous integration pipeline for Skill Schedule. See docs/adr/0009-jenkins-ci.md.
pipeline {
  agent {
    docker {
      image 'mcr.microsoft.com/dotnet/sdk:10.0'
      // Keep the HOME and NuGet cache inside the workspace so the container user can write to them.
      args '-e HOME=/tmp -e DOTNET_CLI_HOME=/tmp -e NUGET_PACKAGES=/tmp/.nuget/packages'
    }
  }

  options {
    timeout(time: 20, unit: 'MINUTES')
    disableConcurrentBuilds()
    buildDiscarder(logRotator(numToKeepStr: '20'))
  }

  triggers {
    // Fallback when Jenkins cannot receive GitHub webhooks. Harmless if a webhook is also configured.
    pollSCM('H/5 * * * *')
  }

  environment {
    SOLUTION = 'Skill-Schedule-API/SkillScheduleAPI.slnx'
    CONFIGURATION = 'Release'
    DOTNET_CLI_TELEMETRY_OPTOUT = '1'
    DOTNET_NOLOGO = '1'
    DOTNET_SKIP_FIRST_TIME_EXPERIENCE = '1'
  }

  stages {
    stage('Restore') {
      steps {
        sh 'dotnet restore "$SOLUTION"'
      }
    }

    stage('Build') {
      steps {
        sh 'dotnet build "$SOLUTION" --configuration "$CONFIGURATION" --no-restore'
      }
    }

    stage('Test') {
      steps {
        sh '''
          dotnet test "$SOLUTION" \
            --configuration "$CONFIGURATION" \
            --no-build \
            --logger "trx" \
            --results-directory "$WORKSPACE/TestResults"
        '''
      }
      post {
        always {
          archiveArtifacts artifacts: 'TestResults/**/*.trx', allowEmptyArchive: true
        }
      }
    }

    stage('Vulnerable packages') {
      steps {
        // Replaces Dependabot. Fails the build when a package has a known vulnerability.
        sh '''
          dotnet list "$SOLUTION" package --vulnerable --include-transitive | tee vulnerable-packages.txt
          if grep -q "has the following vulnerable packages" vulnerable-packages.txt; then
            echo "Vulnerable packages found."
            exit 1
          fi
        '''
      }
      post {
        always {
          archiveArtifacts artifacts: 'vulnerable-packages.txt', allowEmptyArchive: true
        }
      }
    }
  }

  post {
    failure {
      script {
        // NOTIFY_EMAIL is a global environment variable defined in Jenkins (Manage Jenkins > System).
        if (env.NOTIFY_EMAIL) {
          mail to: env.NOTIFY_EMAIL,
               subject: "FAILED: ${env.JOB_NAME} #${env.BUILD_NUMBER}",
               body: "The build failed. ${env.BUILD_URL}console"
        }
      }
    }
    fixed {
      script {
        if (env.NOTIFY_EMAIL) {
          mail to: env.NOTIFY_EMAIL,
               subject: "FIXED: ${env.JOB_NAME} #${env.BUILD_NUMBER}",
               body: "The build is passing again. ${env.BUILD_URL}"
        }
      }
    }
  }
}
