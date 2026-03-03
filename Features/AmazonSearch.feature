Feature: AmazonSearch

A short summary of the feature

@AmazonHomePagealidation
Scenario: Validate Amazon Search bar functionalities
	Given I navigated to Amazon Web Page
	When Amazon web page is displayed
	And I click dropdown for search
	When I select element from the dropdown
	And I insert text for search
	When I click search button
	Then Search result is displayed
