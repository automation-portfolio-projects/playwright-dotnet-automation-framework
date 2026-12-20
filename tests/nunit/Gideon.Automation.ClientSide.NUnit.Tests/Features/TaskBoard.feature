@Regression
@E2E
Feature: Task board
    The local demonstration application provides deterministic browser coverage.

    Background:
        Given user has opened the local task board

    @Smoke
    Scenario: Create a task
        When user adds a task named "Prepare CI"
        Then the task "Prepare CI" is visible
        And the task board contains 1 task

    Scenario: Reject an empty task
        When user adds an empty task
        Then the task validation message is "Task name is required."
        And the task board contains 0 tasks

    Scenario: Complete a task
        When user adds a task named "Review pull request"
        And user completes the task "Review pull request"
        Then the task "Review pull request" is completed
        And the task board contains 1 task
