# frozen_string_literal: true

require_relative 'http_lines'

module Binacle
  module Docs
    module Markup
      # The head of a request or response example, which names its call.
      module ExampleHeads
        include HttpLines

        private

        # An example's head names the call: the method and path over a request, the status over a response.
        # JSON after a Response Example, up to the next heading, is another response. Every example in the docs
        # is a success, so the status is 200.
        def name_example_heads(fragment)
          call = nil
          answering = false
          fragment.css('h2, h3, p, div[data-code-block]').each do |element|
            case element.name
            when 'h2', 'h3' then answering = false
            when 'p' then call = call_in(element) || call
            else answering = name_example_head(element, call, answering)
            end
          end
        end

        def call_in(paragraph)
          paragraph.css('code').filter_map { |code| code.text.match(CALL) }.first
        end

        def name_example_head(block, call, answering)
          label = block.at_css('[data-code-lang]')
          return answering unless label

          text = text_before(block)
          if call && text.start_with?('Request Example')
            label.replace(http_line(badges(call[0])))
          elsif text.start_with?('Response Example') || (answering && block.at_css('code[data-lang=json]'))
            label.replace(http_line(badges('200')))
            return true
          end
          answering
        end

        def text_before(block)
          before = block.previous_element
          before&.name == 'p' ? before.text.strip : ''
        end
      end
    end
  end
end
