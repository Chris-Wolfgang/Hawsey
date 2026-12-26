type: fix

The iOS and Mac Catalyst apps start through UIKit's scene lifecycle, which apps built with the iOS 27 SDK need to launch. The Mac app now needs macOS 14 or later.
