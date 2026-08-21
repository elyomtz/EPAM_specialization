Feature: ValidateNavigation

Validate navigation to Services section

Scenario: Navigate to the Services section in EPAM website
    Given I open the browser
	When I navigate to "https://www.epam.com"
	And I click the button that accept the cookies
	And I select the "Services" link in the main navigation menu
    And From the dropdown I click service category <category>
	Then the page title should contain category <category>

	Examples: 
	| category       |
	| Generative AI  |
	| Responsible AI |