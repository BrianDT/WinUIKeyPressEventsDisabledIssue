# WinUIKeyPressEventsDisabledIssue

The sample at
https://github.com/BrianDT/WinUIKeyPressEventsDisabledIssue.git
contains both Uno and WinUI solutions, both of which exhibit the issue.

Reproduces an issue where the key press handlers are disabled if the mouse is clicked.
However, the issue can be worked around by adding a ScrolView at the top level.

Is this a bug or by design? and does anybody know why?

I assume that if this is an issue it is a WinUI issue not a Uno Issue however I thought I would ask here first.


