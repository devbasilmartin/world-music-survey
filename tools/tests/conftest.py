import os
import sys

# Let the tests import the tools as plain modules, the way the tools import each other.
sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
