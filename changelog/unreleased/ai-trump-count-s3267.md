type: internal

`SimpleAiStrategy` counts the trumps already played without a filtering `if` in its loop (InspectCode S3267), keeping the lead analysis allocation-free.
